using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem.Admin
{
    public partial class ChangePassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
            }
        }

        protected void BtnUpdatePassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (newPassword.Length < 6)
            {
                ShowAlert("New password must be at least 6 characters long.", "danger");
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowAlert("New password and confirm password do not match.", "danger");
                return;
            }

            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                string currentHash = DBConnection.ComputeSHA256Hash(currentPassword);
                string newHash = DBConnection.ComputeSHA256Hash(newPassword);

                // Verify existing password
                SqlParameter[] checkParams = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = currentHash }
                };

                object match = DBConnection.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Users WHERE UserID = @UserID AND PasswordHash = @PasswordHash",
                    checkParams
                );

                if (Convert.ToInt32(match) > 0)
                {
                    // Update to new hashed password
                    SqlParameter[] updateParams = new SqlParameter[]
                    {
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                        new SqlParameter("@NewPasswordHash", SqlDbType.NVarChar, 255) { Value = newHash }
                    };

                    DBConnection.ExecuteNonQuery(
                        "UPDATE dbo.Users SET PasswordHash = @NewPasswordHash WHERE UserID = @UserID",
                        updateParams
                    );

                    ShowAlert("Password has been changed successfully.", "success");
                    txtCurrentPassword.Text = string.Empty;
                    txtNewPassword.Text = string.Empty;
                    txtConfirmPassword.Text = string.Empty;
                }
                else
                {
                    ShowAlert("Current password is incorrect.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to change password: " + ex.Message, "danger");
            }
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = string.Format("<i class='bi bi-info-circle-fill me-2'></i>{0}", message);
        }
    }
}
