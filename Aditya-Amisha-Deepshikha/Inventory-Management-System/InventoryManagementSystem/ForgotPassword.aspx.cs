using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class ForgotPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnSendReset_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string identifier = txtIdentifier.Text.Trim();

            try
            {
                string query = "SELECT UserID, Username, FullName, Email FROM dbo.Users WHERE Username = @Identifier OR Email = @Identifier";
                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@Identifier", SqlDbType.NVarChar, 100) { Value = identifier } };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int userId = Convert.ToInt32(row["UserID"]);
                    string username = row["Username"].ToString();
                    string fullName = row["FullName"] != DBNull.Value ? row["FullName"].ToString() : username;
                    string email = row["Email"] != DBNull.Value ? row["Email"].ToString() : "";

                    // Generate secure token
                    string resetToken = Guid.NewGuid().ToString("N").Substring(0, 16);

                    // Save token with 15-minute expiry
                    DBConnection.ExecuteNonQuery(@"
                        UPDATE dbo.Users 
                        SET PasswordResetToken = @Token, 
                            PasswordResetExpiry = DATEADD(MINUTE, 15, GETDATE()) 
                        WHERE UserID = @UserID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@Token", SqlDbType.NVarChar, 100) { Value = resetToken },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                        }
                    );

                    string statusNotice;
                    EmailService.SendPasswordResetEmail(email, fullName, resetToken, out statusNotice);

                    pnlResetAction.Visible = true;
                    lnkResetDirect.NavigateUrl = string.Format("~/ResetPassword.aspx?user={0}&token={1}", Server.UrlEncode(username), resetToken);

                    ShowAlert("Password reset instructions have been issued. Click the link below to set a new password.", "success");
                }
                else
                {
                    ShowAlert("No account was found with the specified username or email address.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error processing recovery request: " + ex.Message, "danger");
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}
