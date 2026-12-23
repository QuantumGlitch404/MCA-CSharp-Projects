using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class Register : Page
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
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            if (!IsPostBack)
            {
                if (Session["Username"] != null && Session["UserID"] != null)
                {
                    Response.Redirect("~/Dashboard.aspx");
                }
            }
        }

        protected void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowAlert("Please fill in all required fields.", "danger");
                return;
            }

            try
            {
                // Check if username already exists
                string checkUsernameQuery = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username";
                SqlParameter[] pUsername = new SqlParameter[] { new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username } };
                int userCount = Convert.ToInt32(DBConnection.ExecuteScalar(checkUsernameQuery, pUsername));
                if (userCount > 0)
                {
                    ShowAlert("The username '<b>" + Server.HtmlEncode(username) + "</b>' is already taken. Please choose another.", "warning");
                    return;
                }

                // Check if email already exists
                string checkEmailQuery = "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email";
                SqlParameter[] pEmail = new SqlParameter[] { new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email } };
                int emailCount = Convert.ToInt32(DBConnection.ExecuteScalar(checkEmailQuery, pEmail));
                if (emailCount > 0)
                {
                    ShowAlert("An account with the email '<b>" + Server.HtmlEncode(email) + "</b>' already exists. Please sign in instead.", "warning");
                    return;
                }

                // Hash password securely with SHA-256
                string passwordHash = DBConnection.ComputeSHA256Hash(password);

                // Insert into dbo.Users
                string insertQuery = @"
                    INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName, Email, MobileNumber, TwoFactorEnabled, AuthProvider, CreatedDate)
                    VALUES (@Username, @PasswordHash, 'Operator', @FullName, @Email, @MobileNumber, 0, 'Local', GETDATE());
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] insertParams = new SqlParameter[]
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                    new SqlParameter("@MobileNumber", SqlDbType.NVarChar, 20) { Value = mobile }
                };

                object newId = DBConnection.ExecuteScalar(insertQuery, insertParams);
                int newUserId = Convert.ToInt32(newId);

                // Add in-app welcome notification
                NotificationService.AddNotification(
                    "Account Registered Successfully",
                    "Welcome " + fullName + "! Your account has been registered and is ready for use.",
                    "System",
                    "~/Dashboard.aspx",
                    newUserId
                );

                Response.Redirect("~/Login.aspx?msg=registered&user=" + Server.UrlEncode(username), false);
            }
            catch (Exception ex)
            {
                ShowAlert("Registration error: " + ex.Message, "danger");
            }
        }

        protected void BtnGooglePostBack_Click(object sender, EventArgs e)
        {
            string credential = hfGoogleCredential.Value;
            if (string.IsNullOrWhiteSpace(credential)) return;

            try
            {
                // Decode Google JWT payload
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
                        string queryCheck = "SELECT UserID, Username, Role, FullName, Email, TwoFactorEnabled FROM dbo.Users WHERE GoogleId = @GoogleId OR Email = @Email";
                        SqlParameter[] p = new SqlParameter[]
                        {
                            new SqlParameter("@GoogleId", SqlDbType.NVarChar, 100) { Value = googleSub },
                            new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email }
                        };

                        DataTable dt = DBConnection.ExecuteDataTable(queryCheck, p);
                        int userId;
                        string username;
                        string role;

                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            userId = Convert.ToInt32(row["UserID"]);
                            username = row["Username"].ToString();
                            role = row["Role"].ToString();

                            // Update Google ID if not set
                            DBConnection.ExecuteNonQuery(
                                "UPDATE dbo.Users SET GoogleId = @GoogleId, AuthProvider = 'Google', LastLoginDate = GETDATE() WHERE UserID = @UserID",
                                new SqlParameter[] {
                                    new SqlParameter("@GoogleId", SqlDbType.NVarChar, 100) { Value = googleSub },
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
                                INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName, Email, ProfileImage, GoogleId, AuthProvider, EmailVerified, CreatedDate, LastLoginDate)
                                VALUES (@Username, @PasswordHash, 'Operator', @FullName, @Email, @ProfileImage, @GoogleId, 'Google', 1, GETDATE(), GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            object res = DBConnection.ExecuteScalar(insertQuery, new SqlParameter[]
                            {
                                new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = generatedUsername },
                                new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = dummyHash },
                                new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = name },
                                new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                                new SqlParameter("@ProfileImage", SqlDbType.NVarChar, 255) { Value = (object)picture ?? DBNull.Value },
                                new SqlParameter("@GoogleId", SqlDbType.NVarChar, 100) { Value = googleSub }
                            });

                            userId = Convert.ToInt32(res);
                            username = generatedUsername;
                            role = "Operator";
                        }

                        // Set full session
                        Session["UserID"] = userId.ToString();
                        Session["Username"] = username;
                        Session["Role"] = role;
                        Session["FullName"] = name;
                        Session["Email"] = email;

                        Response.Redirect("~/Dashboard.aspx", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Google registration failed: " + ex.Message, "danger");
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
