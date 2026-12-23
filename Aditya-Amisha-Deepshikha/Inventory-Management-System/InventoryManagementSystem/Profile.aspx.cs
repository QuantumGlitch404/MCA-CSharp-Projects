using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class Profile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            try
            {
                string query = @"
                    SELECT UserID, Username, Role, FullName, Email, MobileNumber, ProfileImage, 
                           TwoFactorEnabled, AuthProvider, CreatedDate, LastLoginDate, LastLoginIP, EmailVerified
                    FROM dbo.Users
                    WHERE UserID = @UserID";

                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } };
                DataTable dt = DBConnection.ExecuteDataTable(query, p);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    string username = row["Username"].ToString();
                    string fullName = row["FullName"] != DBNull.Value ? row["FullName"].ToString() : username;
                    string email = row["Email"] != DBNull.Value ? row["Email"].ToString() : "";
                    string mobile = row["MobileNumber"] != DBNull.Value ? row["MobileNumber"].ToString() : "";
                    string role = row["Role"].ToString();
                    string authProvider = row["AuthProvider"] != DBNull.Value ? row["AuthProvider"].ToString() : "Local";
                    string profileImage = row["ProfileImage"] != DBNull.Value ? row["ProfileImage"].ToString() : null;
                    bool twoFactor = row["TwoFactorEnabled"] != DBNull.Value && Convert.ToBoolean(row["TwoFactorEnabled"]);
                    DateTime createdDate = Convert.ToDateTime(row["CreatedDate"]);
                    DateTime? lastLogin = row["LastLoginDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["LastLoginDate"]) : null;
                    string lastIp = row["LastLoginIP"] != DBNull.Value ? row["LastLoginIP"].ToString() : "127.0.0.1";
                    bool emailVerified = row["EmailVerified"] != DBNull.Value && Convert.ToBoolean(row["EmailVerified"]);

                    litProfileFullName.Text = Server.HtmlEncode(fullName);
                    litProfileUsername.Text = Server.HtmlEncode(username);
                    litProfileRole.Text = role;
                    litAuthProvider.Text = authProvider;

                    litCreatedDate.Text = createdDate.ToString("dd MMM yyyy");
                    litLastLogin.Text = lastLogin.HasValue ? lastLogin.Value.ToString("dd MMM yyyy, hh:mm tt") : "Current Session";
                    litLastIP.Text = lastIp;

                    txtFullName.Text = fullName;
                    txtMobileNumber.Text = mobile;
                    txtEmail.Text = email;

                    // Profile Image display
                    if (!string.IsNullOrEmpty(profileImage))
                    {
                        imgProfile.ImageUrl = ResolveUrl(profileImage);
                        imgProfile.Visible = true;
                        pnlAvatarPlaceholder.Visible = false;
                    }
                    else
                    {
                        imgProfile.Visible = false;
                        pnlAvatarPlaceholder.Visible = true;
                    }

                    // 2FA status
                    if (twoFactor)
                    {
                        lbl2FABadge.Text = "ACTIVE";
                        lbl2FABadge.CssClass = "badge bg-success";
                        lit2FAStatusText.Text = "<span class='text-success fw-bold'><i class='bi bi-shield-check'></i> Enabled</span>";
                        btnToggle2FA.Text = "Disable 2FA";
                        btnToggle2FA.CssClass = "btn btn-outline-danger fw-semibold btn-sm";
                        lit2FAExpl.Text = "Two-Factor Authentication is currently protecting your account.";
                    }
                    else
                    {
                        lbl2FABadge.Text = "DISABLED";
                        lbl2FABadge.CssClass = "badge bg-secondary";
                        lit2FAStatusText.Text = "<span class='text-muted'>Disabled</span>";
                        btnToggle2FA.Text = "Enable 2FA";
                        btnToggle2FA.CssClass = "btn btn-warning fw-semibold text-dark btn-sm";
                        lit2FAExpl.Text = "Two-Factor Authentication is currently not active.";
                    }

                    // Email verification badge
                    if (emailVerified)
                    {
                        litEmailVerifiedBadge.Text = "<i class='bi bi-patch-check-fill text-success' title='Email Verified'></i>";
                    }
                    else
                    {
                        litEmailVerifiedBadge.Text = "<i class='bi bi-exclamation-circle text-warning' title='Email Unverified'></i>";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading profile: " + ex.Message, "danger");
            }
        }

        protected void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int userId = Convert.ToInt32(Session["UserID"]);
            string fullName = txtFullName.Text.Trim();
            string mobile = txtMobileNumber.Text.Trim();
            string email = txtEmail.Text.Trim();

            try
            {
                // Check if email changed and if duplicate exists
                string checkEmailQuery = "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email AND UserID != @UserID";
                SqlParameter[] pCheck = new SqlParameter[]
                {
                    new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                };

                int dupCount = Convert.ToInt32(DBConnection.ExecuteScalar(checkEmailQuery, pCheck));
                if (dupCount > 0)
                {
                    ShowAlert("The email address '<b>" + Server.HtmlEncode(email) + "</b>' is already registered by another user.", "warning");
                    return;
                }

                string updateQuery = @"
                    UPDATE dbo.Users 
                    SET FullName = @FullName, 
                        MobileNumber = @MobileNumber, 
                        Email = @Email 
                    WHERE UserID = @UserID";

                SqlParameter[] pUpdate = new SqlParameter[]
                {
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName },
                    new SqlParameter("@MobileNumber", SqlDbType.NVarChar, 20) { Value = (object)mobile ?? DBNull.Value },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                };

                DBConnection.ExecuteNonQuery(updateQuery, pUpdate);

                // Update session
                Session["FullName"] = fullName;
                Session["Email"] = email;

                NotificationService.AddNotification(
                    "Profile Updated",
                    "Your personal profile details were updated successfully.",
                    "System",
                    "~/Profile.aspx",
                    userId
                );

                ShowAlert("Profile details updated successfully.", "success");
                LoadUserProfile();
            }
            catch (Exception ex)
            {
                ShowAlert("Error updating profile: " + ex.Message, "danger");
            }
        }

        protected void BtnUploadPhoto_Click(object sender, EventArgs e)
        {
            if (!fuProfileImage.HasFile)
            {
                ShowAlert("Please select an image file to upload.", "warning");
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);

            try
            {
                // 1. File Size Validation (Max 2MB)
                if (fuProfileImage.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    ShowAlert("File size exceeds maximum limit of 2 MB.", "danger");
                    return;
                }

                // 2. File Extension Validation
                string ext = Path.GetExtension(fuProfileImage.FileName).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
                {
                    ShowAlert("Invalid file format. Allowed formats: .jpg, .jpeg, .png, .webp.", "danger");
                    return;
                }

                // 3. MIME Type Validation
                string mimeType = fuProfileImage.PostedFile.ContentType.ToLowerInvariant();
                if (mimeType != "image/jpeg" && mimeType != "image/pjpeg" && mimeType != "image/png" && mimeType != "image/webp")
                {
                    ShowAlert("Invalid image MIME type detected. Please upload a genuine image file.", "danger");
                    return;
                }

                // 4. Save file securely with sanitized unique filename
                string uploadFolder = Server.MapPath("~/Uploads/Profiles/");
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string safeFileName = string.Format("user_{0}_{1}{2}", userId, DateTime.Now.ToString("yyyyMMddHHmmss"), ext);
                string fullPath = Path.Combine(uploadFolder, safeFileName);
                fuProfileImage.SaveAs(fullPath);

                string relativePath = "~/Uploads/Profiles/" + safeFileName;

                // 5. Update User Profile Image path in DB
                DBConnection.ExecuteNonQuery(
                    "UPDATE dbo.Users SET ProfileImage = @ProfileImage WHERE UserID = @UserID",
                    new SqlParameter[]
                    {
                        new SqlParameter("@ProfileImage", SqlDbType.NVarChar, 255) { Value = relativePath },
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                    }
                );

                ShowAlert("Profile picture updated successfully!", "success");
                LoadUserProfile();
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to upload profile photo: " + ex.Message, "danger");
            }
        }

        protected void BtnToggle2FA_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            try
            {
                // Toggle TwoFactorEnabled
                DBConnection.ExecuteNonQuery(@"
                    UPDATE dbo.Users 
                    SET TwoFactorEnabled = CASE WHEN TwoFactorEnabled = 1 THEN 0 ELSE 1 END,
                        TwoFactorSecret = NULL,
                        OtpExpiry = NULL,
                        OtpAttempts = 0
                    WHERE UserID = @UserID",
                    new SqlParameter[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } }
                );

                // Check new status
                object res = DBConnection.ExecuteScalar("SELECT TwoFactorEnabled FROM dbo.Users WHERE UserID = " + userId);
                bool isNowEnabled = Convert.ToBoolean(res);

                string statusMsg = isNowEnabled
                    ? "Two-Factor Authentication (2FA) is now ENABLED on your account."
                    : "Two-Factor Authentication (2FA) has been DISABLED.";

                NotificationService.AddNotification(
                    "Security Setting Changed",
                    statusMsg,
                    "System",
                    "~/Profile.aspx",
                    userId
                );

                ShowAlert(statusMsg, isNowEnabled ? "success" : "info");
                LoadUserProfile();
            }
            catch (Exception ex)
            {
                ShowAlert("Error changing 2FA setting: " + ex.Message, "danger");
            }
        }

        protected void BtnUpdatePassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int userId = Convert.ToInt32(Session["UserID"]);
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            try
            {
                string oldHash = DBConnection.ComputeSHA256Hash(currentPassword);
                string newHash = DBConnection.ComputeSHA256Hash(newPassword);

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@OldPasswordHash", SqlDbType.NVarChar, 255) { Value = oldHash },
                    new SqlParameter("@NewPasswordHash", SqlDbType.NVarChar, 255) { Value = newHash }
                };

                DataTable dt = DBConnection.ExecuteStoredProcedure("dbo.sp_ChangePassword", p);
                if (dt != null && dt.Rows.Count > 0)
                {
                    int success = Convert.ToInt32(dt.Rows[0]["Success"]);
                    string message = dt.Rows[0]["Message"].ToString();

                    if (success == 1)
                    {
                        ShowAlert(message, "success");
                        txtCurrentPassword.Text = string.Empty;
                        txtNewPassword.Text = string.Empty;
                        txtConfirmNewPassword.Text = string.Empty;

                        NotificationService.AddNotification(
                            "Password Updated",
                            "Your account password was successfully updated.",
                            "System",
                            "~/Profile.aspx",
                            userId
                        );
                    }
                    else
                    {
                        ShowAlert(message, "danger");
                    }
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
