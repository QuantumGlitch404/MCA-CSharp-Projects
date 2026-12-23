using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class ResetPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string username = Request.QueryString["user"];
                string token = Request.QueryString["token"];

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(token))
                {
                    Response.Redirect("~/Login.aspx?msg=unauthorized");
                    return;
                }

                litUsername.Text = Server.HtmlEncode(username);

                // Verify token validity
                string query = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username AND PasswordResetToken = @Token AND PasswordResetExpiry > GETDATE()";
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@Token", SqlDbType.NVarChar, 100) { Value = token }
                };

                int count = Convert.ToInt32(DBConnection.ExecuteScalar(query, p));
                if (count == 0)
                {
                    ShowAlert("This password reset link is invalid or has expired. Please request a new link.", "danger");
                    btnSavePassword.Enabled = false;
                }
            }
        }

        protected void BtnSavePassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string username = Request.QueryString["user"];
            string token = Request.QueryString["token"];
            string newPassword = txtNewPassword.Text;

            try
            {
                string hash = DBConnection.ComputeSHA256Hash(newPassword);

                string updateQuery = @"
                    UPDATE dbo.Users 
                    SET PasswordHash = @Hash, 
                        PasswordResetToken = NULL, 
                        PasswordResetExpiry = NULL 
                    WHERE Username = @Username 
                      AND PasswordResetToken = @Token 
                      AND PasswordResetExpiry > GETDATE();";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Hash", SqlDbType.NVarChar, 255) { Value = hash },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@Token", SqlDbType.NVarChar, 100) { Value = token }
                };

                int affected = DBConnection.ExecuteNonQuery(updateQuery, p);
                if (affected > 0)
                {
                    NotificationService.AddNotification(
                        "Password Changed",
                        "Your account password was successfully reset.",
                        "System",
                        "~/Login.aspx"
                    );

                    Response.Redirect("~/Login.aspx?msg=reset_success", false);
                }
                else
                {
                    ShowAlert("Reset link expired or already used. Please request a new one.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error updating password: " + ex.Message, "danger");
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
