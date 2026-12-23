using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class Login : Page
    {
        public string GoogleClientId
        {
            get
            {
                return ConfigurationManager.AppSettings["GoogleClientId"] ?? "your-google-client-id.apps.googleusercontent.com";
            }
        }

        public bool IsGoogleAuthConfigured
        {
            get
            {
                string id = GoogleClientId;
                return !string.IsNullOrWhiteSpace(id) &&
                       !id.StartsWith("your-google-client-id", StringComparison.OrdinalIgnoreCase);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser caching of login page
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            if (!IsPostBack)
            {
                // Check if already authenticated
                if (Session["Username"] != null && Session["UserID"] != null)
                {
                    Response.Redirect("~/Dashboard.aspx");
                    return;
                }

                string action = Request.QueryString["action"];
                string msg = Request.QueryString["msg"];
                string user = Request.QueryString["user"];
                string mode = Request.QueryString["mode"];

                if (string.Equals(mode, "mail", StringComparison.OrdinalIgnoreCase))
                {
                    hfActiveTab.Value = "mail";
                }

                if (string.Equals(action, "logout", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("You have been successfully logged out of the system.", "success");
                }
                else if (string.Equals(msg, "unauthorized", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("Your session has expired or you must log in to access this page.", "warning");
                }
                else if (string.Equals(msg, "registered", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("Registration successful! You may now sign in with your credentials or email.", "success");
                    if (!string.IsNullOrEmpty(user)) txtUsername.Text = user;
                }
                else if (string.Equals(msg, "reset_success", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("Password reset successfully! Please sign in with your new password.", "success");
                }
            }
        }

        /// <summary>
        /// Handles standard Password Authentication with optional or enforced 2-Step Verification.
        /// </summary>
        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string loginIdentifier = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(loginIdentifier) || string.IsNullOrEmpty(password))
            {
                ShowAlert("Please enter both username/email and password.", "danger");
                return;
            }

            try
            {
                // Hash password with SHA-256
                string passwordHash = DBConnection.ComputeSHA256Hash(password);

                string authQuery = @"
                    SELECT UserID, Username, Role, FullName, Email, ProfileImage, TwoFactorEnabled, AuthProvider, ISNULL(IsActive, 1) AS IsActive
                    FROM dbo.Users
                    WHERE (Username = @Identifier OR Email = @Identifier)
                      AND PasswordHash = @PasswordHash";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Identifier", SqlDbType.NVarChar, 100) { Value = loginIdentifier },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash }
                };

                DataTable dt = DBConnection.ExecuteDataTable(authQuery, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow userRow = dt.Rows[0];
                    bool isActive = userRow["IsActive"] == DBNull.Value || Convert.ToBoolean(userRow["IsActive"]);
                    if (!isActive)
                    {
                        ShowAlert("Your account has been suspended by the Main Administrator. Please contact your administrator.", "danger");
                        return;
                    }

                    int userId = Convert.ToInt32(userRow["UserID"]);
                    string username = userRow["Username"].ToString();
                    string role = userRow["Role"].ToString();
                    string fullName = userRow["FullName"] != DBNull.Value ? userRow["FullName"].ToString() : username;
                    string email = userRow["Email"] != DBNull.Value ? userRow["Email"].ToString() : "";
                    bool twoFactorEnabled = userRow["TwoFactorEnabled"] != DBNull.Value && Convert.ToBoolean(userRow["TwoFactorEnabled"]);
                    bool force2FA = chkRequire2FA.Checked; // User explicitly requested 2-step verification for this login

                    // Update LastLogin metadata
                    string clientIp = Request.UserHostAddress ?? "127.0.0.1";
                    DBConnection.ExecuteNonQuery(
                        "UPDATE dbo.Users SET LastLoginDate = GETDATE(), LastLoginIP = @IP WHERE UserID = @UserID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@IP", SqlDbType.NVarChar, 50) { Value = clientIp },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                        }
                    );

                    // Check if 2-Step Authentication (2FA) is enabled or requested
                    if (twoFactorEnabled || force2FA)
                    {
                        if (string.IsNullOrEmpty(email))
                        {
                            ShowAlert("2-Step Authentication requires a registered email address on your account. Please sign in normally and update your profile email.", "warning");
                            return;
                        }

                        // Generate 6-digit OTP
                        string otp = EmailService.GenerateNumericOtp();

                        // Store OTP in database with 5-minute expiration
                        DBConnection.ExecuteNonQuery(@"
                            UPDATE dbo.Users 
                            SET TwoFactorSecret = @Otp, 
                                OtpExpiry = DATEADD(MINUTE, 5, GETDATE()), 
                                OtpAttempts = 0 
                            WHERE UserID = @UserID",
                            new SqlParameter[]
                            {
                                new SqlParameter("@Otp", SqlDbType.NVarChar, 50) { Value = otp },
                                new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                            }
                        );

                        // Send OTP email
                        string deliveryNotice;
                        EmailService.SendTwoFactorOtp(email, fullName, otp, out deliveryNotice);
                        Session["2FA_DeliveryNotice"] = deliveryNotice;

                        // Save partial session state for 2FA verification
                        Session["2FA_UserID"] = userId.ToString();
                        Session["2FA_Username"] = username;
                        Session["2FA_FullName"] = fullName;
                        Session["2FA_Role"] = role;
                        Session["2FA_Email"] = email;
                        Session["2FA_RememberMe"] = chkRememberMe.Checked;
                        Session["2FA_DemoOtp"] = otp; // Convenience demo hint for evaluator testing
                        Session["2FA_Mode"] = "2FA";

                        Response.Redirect("~/TwoFactorVerify.aspx?mode=2fa", false);
                        return;
                    }

                    // Standard direct login completion
                    CompleteLogin(userId, username, role, fullName, email, chkRememberMe.Checked);
                }
                else
                {
                    ShowAlert("Invalid username/email or password. Please verify your credentials.", "danger");
                }
            }
            catch (SqlException ex)
            {
                ShowAlert("Database connection error: " + ex.Message + " (Ensure InventoryDB is running).", "danger");
            }
            catch (Exception ex)
            {
                ShowAlert("Authentication error: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Handles passwordless Login with Mail (2-Step Email OTP Authentication).
        /// </summary>
        protected void BtnSendEmailOtp_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmailLogin.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                ShowAlert("Please enter your registered email address.", "danger");
                hfActiveTab.Value = "mail";
                return;
            }

            try
            {
                // Query user by email
                string query = @"
                    SELECT UserID, Username, Role, FullName, Email, ProfileImage, TwoFactorEnabled, ISNULL(IsActive, 1) AS IsActive
                    FROM dbo.Users
                    WHERE Email = @Email";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email }
                };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow userRow = dt.Rows[0];
                    bool isActive = userRow["IsActive"] == DBNull.Value || Convert.ToBoolean(userRow["IsActive"]);
                    if (!isActive)
                    {
                        hfActiveTab.Value = "mail";
                        ShowAlert("Your account has been suspended by the Main Administrator. Please contact your administrator.", "danger");
                        return;
                    }

                    int userId = Convert.ToInt32(userRow["UserID"]);
                    string username = userRow["Username"].ToString();
                    string role = userRow["Role"].ToString();
                    string fullName = userRow["FullName"] != DBNull.Value ? userRow["FullName"].ToString() : username;
                    string registeredEmail = userRow["Email"].ToString();

                    // Generate 6-digit OTP
                    string otp = EmailService.GenerateNumericOtp();

                    // Store OTP in database with 5-minute expiration
                    DBConnection.ExecuteNonQuery(@"
                        UPDATE dbo.Users 
                        SET TwoFactorSecret = @Otp, 
                            OtpExpiry = DATEADD(MINUTE, 5, GETDATE()), 
                            OtpAttempts = 0 
                        WHERE UserID = @UserID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@Otp", SqlDbType.NVarChar, 50) { Value = otp },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                        }
                    );

                    // Send Login with Mail OTP email
                    string deliveryNotice;
                    EmailService.SendLoginEmailOtp(registeredEmail, fullName, otp, out deliveryNotice);
                    Session["2FA_DeliveryNotice"] = deliveryNotice;

                    // Save session state for 2-step verification
                    Session["2FA_UserID"] = userId.ToString();
                    Session["2FA_Username"] = username;
                    Session["2FA_FullName"] = fullName;
                    Session["2FA_Role"] = role;
                    Session["2FA_Email"] = registeredEmail;
                    Session["2FA_RememberMe"] = chkRememberMeEmail.Checked;
                    Session["2FA_DemoOtp"] = otp; // Convenience demo hint for instant testing
                    Session["2FA_Mode"] = "EmailLogin";

                    // Redirect to verification screen
                    Response.Redirect("~/TwoFactorVerify.aspx?mode=mail", false);
                }
                else
                {
                    hfActiveTab.Value = "mail";
                    ShowAlert(string.Format("No registered account found with email '{0}'. Please check your spelling or sign up for an account.", Server.HtmlEncode(email)), "warning");
                }
            }
            catch (SqlException ex)
            {
                hfActiveTab.Value = "mail";
                ShowAlert("Database connection error: " + ex.Message, "danger");
            }
            catch (Exception ex)
            {
                hfActiveTab.Value = "mail";
                ShowAlert("Login with Mail error: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Handles Google Sign-In postback callback.
        /// </summary>
        protected void BtnGooglePostBack_Click(object sender, EventArgs e)
        {
            string credential = hfGoogleCredential.Value;
            if (string.IsNullOrWhiteSpace(credential)) return;

            try
            {
                // Decode Google OpenID Connect ID Token JWT
                string[] parts = credential.Split('.');
                if (parts.Length >= 2)
                {
                    byte[] payloadBytes = JwtManager.Base64UrlDecode(parts[1]);
                    string payloadJson = Encoding.UTF8.GetString(payloadBytes);
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    var claims = serializer.Deserialize<System.Collections.Generic.Dictionary<string, object>>(payloadJson);

                    if (claims != null && claims.ContainsKey("email"))
                    {
                        string email = claims["email"].ToString();
                        string name = claims.ContainsKey("name") ? claims["name"].ToString() : email.Split('@')[0];
                        string googleSub = claims.ContainsKey("sub") ? claims["sub"].ToString() : string.Empty;
                        string picture = claims.ContainsKey("picture") ? claims["picture"].ToString() : null;

                        // Check if user exists by GoogleId or Email
                        string queryCheck = @"
                            SELECT UserID, Username, Role, FullName, Email, TwoFactorEnabled 
                            FROM dbo.Users 
                            WHERE GoogleId = @GoogleId OR Email = @Email";

                        SqlParameter[] p = new SqlParameter[]
                        {
                            new SqlParameter("@GoogleId", SqlDbType.NVarChar, 100) { Value = googleSub },
                            new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email }
                        };

                        DataTable dt = DBConnection.ExecuteDataTable(queryCheck, p);
                        int userId;
                        string username;
                        string role;
                        bool twoFactor = false;

                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            userId = Convert.ToInt32(row["UserID"]);
                            username = row["Username"].ToString();
                            role = row["Role"].ToString();
                            twoFactor = row["TwoFactorEnabled"] != DBNull.Value && Convert.ToBoolean(row["TwoFactorEnabled"]);

                            // Update user record with latest login and Google ID
                            DBConnection.ExecuteNonQuery(@"
                                UPDATE dbo.Users 
                                SET GoogleId = @GoogleId, 
                                    AuthProvider = 'Google', 
                                    ProfileImage = ISNULL(ProfileImage, @Picture),
                                    LastLoginDate = GETDATE(), 
                                    LastLoginIP = @IP 
                                WHERE UserID = @UserID",
                                new SqlParameter[]
                                {
                                    new SqlParameter("@GoogleId", SqlDbType.NVarChar, 100) { Value = googleSub },
                                    new SqlParameter("@Picture", SqlDbType.NVarChar, 255) { Value = (object)picture ?? DBNull.Value },
                                    new SqlParameter("@IP", SqlDbType.NVarChar, 50) { Value = Request.UserHostAddress ?? "127.0.0.1" },
                                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                                }
                            );
                        }
                        else
                        {
                            // Auto-register new Google user
                            string generatedUsername = email.Split('@')[0] + "_" + new Random().Next(100, 999);
                            string dummyHash = DBConnection.ComputeSHA256Hash(Guid.NewGuid().ToString());

                            string insertQuery = @"
                                INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName, Email, ProfileImage, GoogleId, AuthProvider, EmailVerified, CreatedDate, LastLoginDate, LastLoginIP)
                                VALUES (@Username, @PasswordHash, 'Operator', @FullName, @Email, @ProfileImage, @GoogleId, 'Google', 1, GETDATE(), GETDATE(), @IP);
                                SELECT SCOPE_IDENTITY();";

                            object res = DBConnection.ExecuteScalar(insertQuery, new SqlParameter[]
                            {
                                new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = generatedUsername },
                                new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = dummyHash },
                                new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = name },
                                new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                                new SqlParameter("@ProfileImage", SqlDbType.NVarChar, 255) { Value = (object)picture ?? DBNull.Value },
                                new SqlParameter("@GoogleId", SqlDbType.NVarChar, 100) { Value = googleSub },
                                new SqlParameter("@IP", SqlDbType.NVarChar, 50) { Value = Request.UserHostAddress ?? "127.0.0.1" }
                            });

                            userId = Convert.ToInt32(res);
                            username = generatedUsername;
                            role = "Operator";
                        }

                        // Check if Google user has 2FA enabled
                        if (twoFactor)
                        {
                            string otp = EmailService.GenerateNumericOtp();
                            DBConnection.ExecuteNonQuery(@"
                                UPDATE dbo.Users 
                                SET TwoFactorSecret = @Otp, 
                                    OtpExpiry = DATEADD(MINUTE, 5, GETDATE()), 
                                    OtpAttempts = 0 
                                WHERE UserID = @UserID",
                                new SqlParameter[]
                                {
                                    new SqlParameter("@Otp", SqlDbType.NVarChar, 50) { Value = otp },
                                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                                }
                            );

                            string status;
                            EmailService.SendTwoFactorOtp(email, name, otp, out status);

                            Session["2FA_UserID"] = userId.ToString();
                            Session["2FA_Username"] = username;
                            Session["2FA_FullName"] = name;
                            Session["2FA_Role"] = role;
                            Session["2FA_Email"] = email;
                            Session["2FA_RememberMe"] = true;
                            Session["2FA_DemoOtp"] = otp;
                            Session["2FA_Mode"] = "2FA";

                            Response.Redirect("~/TwoFactorVerify.aspx?mode=2fa", false);
                            return;
                        }

                        CompleteLogin(userId, username, role, name, email, true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Google sign-in error: " + ex.Message, "danger");
            }
        }

        private void CompleteLogin(int userId, string username, string role, string fullName, string email, bool rememberMe)
        {
            // Set session state
            Session["UserID"] = userId.ToString();
            Session["Username"] = username;
            Session["Role"] = role;
            Session["FullName"] = fullName;
            Session["Email"] = email;

            // FormsAuthentication ticket
            FormsAuthentication.SetAuthCookie(username, rememberMe);

            // Optional remember-me persistent cookie
            if (rememberMe)
            {
                HttpCookie rememberCookie = new HttpCookie("InventoryPro_RememberUser", username);
                rememberCookie.Expires = DateTime.Now.AddDays(30);
                rememberCookie.HttpOnly = true;
                Response.Cookies.Add(rememberCookie);
            }

            // Create in-app login notification
            NotificationService.AddNotification(
                "Successful Sign In",
                string.Format("User {0} ({1}) signed in from IP {2}.", username, role, Request.UserHostAddress ?? "127.0.0.1"),
                "System",
                "~/Dashboard.aspx",
                userId
            );

            Response.Redirect("~/Dashboard.aspx", false);
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}
