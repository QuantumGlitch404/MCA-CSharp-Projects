using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class TwoFactorVerify : Page
    {
        private int MaxAttempts
        {
            get
            {
                int max;
                return int.TryParse(ConfigurationManager.AppSettings["MaxOtpAttempts"], out max) ? max : 5;
            }
        }

        private bool IsEmailLoginMode
        {
            get
            {
                string modeFromQuery = Request.QueryString["mode"];
                string modeFromSession = Session["2FA_Mode"] != null ? Session["2FA_Mode"].ToString() : string.Empty;
                return string.Equals(modeFromQuery, "mail", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(modeFromSession, "EmailLogin", StringComparison.OrdinalIgnoreCase);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser caching
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            if (Session["2FA_UserID"] == null || Session["2FA_Username"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                string email = Session["2FA_Email"] != null ? Session["2FA_Email"].ToString() : "";
                litMaskedEmail.Text = MaskEmail(email);

                // Configure titles and badges based on login mode
                if (IsEmailLoginMode)
                {
                    litModeBadge.Text = "Email sign-in";
                    litVerificationTitle.Text = "Check your inbox";
                    litVerificationSubtitle.Text = "We sent a 6-digit sign-in code to";
                }
                else
                {
                    litModeBadge.Text = "Two-step verification";
                    litVerificationTitle.Text = "Verify it's you";
                    litVerificationSubtitle.Text = "We sent a 6-digit security code to";
                }

                bool showDemoOtp = string.Equals(ConfigurationManager.AppSettings["ShowDemoOtpOnScreen"], "true", StringComparison.OrdinalIgnoreCase);
                if (showDemoOtp && Session["2FA_DemoOtp"] != null)
                {
                    litDemoOtp.Text = Session["2FA_DemoOtp"].ToString();
                    pnlDemoOtp.Visible = true;
                }
                else
                {
                    pnlDemoOtp.Visible = false;
                }

                if (Session["2FA_DeliveryNotice"] != null)
                {
                    string notice = Session["2FA_DeliveryNotice"].ToString();
                    bool isErr = notice.IndexOf("not set", StringComparison.OrdinalIgnoreCase) >= 0 || notice.IndexOf("error", StringComparison.OrdinalIgnoreCase) >= 0;
                    ShowAlert(notice, isErr ? "warning" : "info");
                    Session.Remove("2FA_DeliveryNotice");
                }
            }
        }

        protected void BtnVerifyOtp_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string enteredOtp = txtOtp.Text.Trim();
            int userId = Convert.ToInt32(Session["2FA_UserID"]);

            try
            {
                string query = "SELECT TwoFactorSecret, OtpExpiry, OtpAttempts FROM dbo.Users WHERE UserID = @UserID";
                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string storedOtp = row["TwoFactorSecret"] != DBNull.Value ? row["TwoFactorSecret"].ToString() : string.Empty;
                    DateTime? expiry = row["OtpExpiry"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["OtpExpiry"]) : null;
                    int attempts = row["OtpAttempts"] != DBNull.Value ? Convert.ToInt32(row["OtpAttempts"]) : 0;

                    // Check attempts
                    if (attempts >= MaxAttempts)
                    {
                        ShowAlert("Maximum verification attempts (" + MaxAttempts + ") exceeded. Please click 'Resend Verification Code' to generate a new code.", "danger");
                        return;
                    }

                    // Check expiry
                    if (expiry.HasValue && DateTime.Now > expiry.Value)
                    {
                        ShowAlert("This verification code has expired. Please click 'Resend Verification Code' to receive a new one.", "warning");
                        return;
                    }

                    // Verify matching code
                    if (!string.IsNullOrEmpty(storedOtp) && string.Equals(enteredOtp, storedOtp.Trim()))
                    {
                        // Clear OTP in DB
                        DBConnection.ExecuteNonQuery(
                            "UPDATE dbo.Users SET TwoFactorSecret = NULL, OtpExpiry = NULL, OtpAttempts = 0 WHERE UserID = @UserID",
                            new SqlParameter[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } }
                        );

                        // Finalize Full User Session
                        string username = Session["2FA_Username"].ToString();
                        string role = Session["2FA_Role"] != null ? Session["2FA_Role"].ToString() : "Admin";
                        string fullName = Session["2FA_FullName"] != null ? Session["2FA_FullName"].ToString() : username;
                        string email = Session["2FA_Email"] != null ? Session["2FA_Email"].ToString() : "";
                        bool rememberMe = Session["2FA_RememberMe"] != null && (bool)Session["2FA_RememberMe"];
                        bool isMailLogin = IsEmailLoginMode;

                        // Clear 2FA temp state
                        Session.Remove("2FA_UserID");
                        Session.Remove("2FA_Username");
                        Session.Remove("2FA_Role");
                        Session.Remove("2FA_FullName");
                        Session.Remove("2FA_Email");
                        Session.Remove("2FA_RememberMe");
                        Session.Remove("2FA_DemoOtp");
                        Session.Remove("2FA_Mode");

                        // Grant authenticated session
                        Session["UserID"] = userId.ToString();
                        Session["Username"] = username;
                        Session["Role"] = role;
                        Session["FullName"] = fullName;
                        Session["Email"] = email;

                        FormsAuthentication.SetAuthCookie(username, rememberMe);

                        // Optional remember-me cookie
                        if (rememberMe)
                        {
                            System.Web.HttpCookie rememberCookie = new System.Web.HttpCookie("InventoryPro_RememberUser", username);
                            rememberCookie.Expires = DateTime.Now.AddDays(30);
                            rememberCookie.HttpOnly = true;
                            Response.Cookies.Add(rememberCookie);
                        }

                        // Create in-app login notification
                        string notifTitle = isMailLogin ? "Email Sign-In Verified" : "2-Step Authentication Verified";
                        string notifMsg = isMailLogin
                            ? string.Format("Successful passwordless email login verified for {0} ({1}).", username, email)
                            : string.Format("Successful Two-Factor Authentication login completed for {0}.", username);

                        NotificationService.AddNotification(
                            notifTitle,
                            notifMsg,
                            "System",
                            "~/Dashboard.aspx",
                            userId
                        );

                        Response.Redirect("~/Dashboard.aspx", false);
                    }
                    else
                    {
                        // Increment failed attempts
                        DBConnection.ExecuteNonQuery(
                            "UPDATE dbo.Users SET OtpAttempts = OtpAttempts + 1 WHERE UserID = @UserID",
                            new SqlParameter[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } }
                        );

                        int remaining = MaxAttempts - (attempts + 1);
                        ShowAlert(string.Format("Invalid verification code. {0} attempt(s) remaining before lock.", remaining), "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Verification error: " + ex.Message, "danger");
            }
        }

        protected void BtnResendOtp_Click(object sender, EventArgs e)
        {
            if (Session["2FA_UserID"] == null) return;

            int userId = Convert.ToInt32(Session["2FA_UserID"]);
            string email = Session["2FA_Email"] != null ? Session["2FA_Email"].ToString() : "";
            string fullName = Session["2FA_FullName"] != null ? Session["2FA_FullName"].ToString() : "User";

            string newOtp = EmailService.GenerateNumericOtp();

            DBConnection.ExecuteNonQuery(@"
                UPDATE dbo.Users 
                SET TwoFactorSecret = @Otp, 
                    OtpExpiry = DATEADD(MINUTE, 5, GETDATE()), 
                    OtpAttempts = 0 
                WHERE UserID = @UserID",
                new SqlParameter[]
                {
                    new SqlParameter("@Otp", SqlDbType.NVarChar, 50) { Value = newOtp },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                }
            );

            string status;
            bool sent = IsEmailLoginMode
                ? EmailService.SendLoginEmailOtp(email, fullName, newOtp, out status)
                : EmailService.SendTwoFactorOtp(email, fullName, newOtp, out status);

            bool showDemoOtp = string.Equals(ConfigurationManager.AppSettings["ShowDemoOtpOnScreen"], "true", StringComparison.OrdinalIgnoreCase);
            if (showDemoOtp)
            {
                Session["2FA_DemoOtp"] = newOtp;
                litDemoOtp.Text = newOtp;
                pnlDemoOtp.Visible = true;
            }
            else
            {
                pnlDemoOtp.Visible = false;
            }

            if (sent)
            {
                ShowAlert("A fresh 6-digit verification code has been dispatched to your email (" + MaskEmail(email) + "). Please check your inbox!", "success");
            }
            else
            {
                ShowAlert(status, "warning");
            }
        }

        private string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@")) return "registered email";
            string[] parts = email.Split('@');
            string name = parts[0];
            string domain = parts[1];

            if (name.Length <= 2) return name[0] + "***@" + domain;
            return name[0] + new string('*', name.Length - 2) + name[name.Length - 1] + "@" + domain;
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}
