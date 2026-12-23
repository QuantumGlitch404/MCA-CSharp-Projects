using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Admin
{
    public partial class AdminPanel : Page
    {
        private int CurrentUserId
        {
            get
            {
                int id;
                return Session["UserID"] != null && int.TryParse(Session["UserID"].ToString(), out id) ? id : 0;
            }
        }

        private bool IsCurrentUserMainAdmin()
        {
            string role = Session["Role"] != null ? Session["Role"].ToString() : string.Empty;
            return string.Equals(role, "Main Admin", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            // Strict Role-Based Access Control: Only Main Admin can access the Admin Panel
            if (!IsCurrentUserMainAdmin())
            {
                Response.Redirect("~/Dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadKpiStats();
                BindEmployeesGrid();
            }
        }

        private void LoadKpiStats()
        {
            try
            {
                string sql = @"
                    SELECT
                        COUNT(*) AS TotalUsers,
                        SUM(CASE WHEN Role IN ('Main Admin', 'Admin') THEN 1 ELSE 0 END) AS AdminCount,
                        SUM(CASE WHEN Role NOT IN ('Main Admin', 'Admin') AND ISNULL(IsActive, 1) = 1 THEN 1 ELSE 0 END) AS ActiveEmployees,
                        SUM(CASE WHEN ISNULL(IsActive, 1) = 0 THEN 1 ELSE 0 END) AS SuspendedCount
                    FROM dbo.Users;";

                DataTable dt = DBConnection.ExecuteDataTable(sql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    lblTotalUsers.Text = Convert.ToInt32(r["TotalUsers"]).ToString();
                    lblAdminCount.Text = (r["AdminCount"] != DBNull.Value ? Convert.ToInt32(r["AdminCount"]) : 0).ToString();
                    lblActiveEmployees.Text = (r["ActiveEmployees"] != DBNull.Value ? Convert.ToInt32(r["ActiveEmployees"]) : 0).ToString();
                    lblSuspendedCount.Text = (r["SuspendedCount"] != DBNull.Value ? Convert.ToInt32(r["SuspendedCount"]) : 0).ToString();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load team metrics: " + ex.Message, "danger");
            }
        }

        private void BindEmployeesGrid()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string roleFilter = ddlRoleFilter.SelectedValue;

                List<SqlParameter> parameters = new List<SqlParameter>();
                string sql = @"
                    SELECT
                        UserID,
                        Username,
                        FullName,
                        Email,
                        MobileNumber,
                        Role,
                        Department,
                        ISNULL(IsActive, 1) AS IsActive,
                        ISNULL(TwoFactorEnabled, 0) AS TwoFactorEnabled,
                        CreatedDate,
                        LastLoginDate
                    FROM dbo.Users
                    WHERE 1 = 1";

                if (!string.IsNullOrEmpty(search))
                {
                    sql += " AND (FullName LIKE @Search OR Username LIKE @Search OR Email LIKE @Search OR ISNULL(Department, '') LIKE @Search)";
                    parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 120) { Value = "%" + search + "%" });
                }

                if (!string.IsNullOrEmpty(roleFilter))
                {
                    if (string.Equals(roleFilter, "Main Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        sql += " AND Role IN ('Main Admin', 'Admin')";
                    }
                    else
                    {
                        sql += " AND Role = @RoleFilter";
                        parameters.Add(new SqlParameter("@RoleFilter", SqlDbType.NVarChar, 30) { Value = roleFilter });
                    }
                }

                sql += @"
                    ORDER BY
                        CASE WHEN Role IN ('Main Admin', 'Admin') THEN 0 WHEN Role = 'Manager' THEN 1 ELSE 2 END,
                        CreatedDate DESC;";

                DataTable dt = DBConnection.ExecuteDataTable(sql, parameters.ToArray());
                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
                lblShownCount.Text = dt != null ? dt.Rows.Count.ToString() : "0";
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to load employees: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            BindEmployeesGrid();
        }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlRoleFilter.SelectedIndex = 0;
            BindEmployeesGrid();
        }

        protected void BtnCreateEmployee_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtNewFullName.Text.Trim();
            string username = txtNewUsername.Text.Trim();
            string email = txtNewEmail.Text.Trim();
            string mobile = txtNewMobile.Text.Trim();
            string role = ddlNewRole.SelectedValue;
            string department = txtNewDepartment.Text.Trim();
            string password = txtNewPassword.Text;
            bool enable2FA = chkNew2FA.Checked;

            if (password.Length < 6)
            {
                ShowAlert("Initial password must be at least 6 characters long.", "warning");
                return;
            }

            try
            {
                // Duplicate Username Check
                int userDup = Convert.ToInt32(DBConnection.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username",
                    new SqlParameter[] { new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username } }
                ));
                if (userDup > 0)
                {
                    ShowAlert(string.Format("Username '<strong>{0}</strong>' is already taken. Please pick another username.", Server.HtmlEncode(username)), "warning");
                    return;
                }

                // Duplicate Email Check
                int emailDup = Convert.ToInt32(DBConnection.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email",
                    new SqlParameter[] { new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email } }
                ));
                if (emailDup > 0)
                {
                    ShowAlert(string.Format("Email '<strong>{0}</strong>' is already registered.", Server.HtmlEncode(email)), "warning");
                    return;
                }

                string passwordHash = DBConnection.ComputeSHA256Hash(password);

                string insertSql = @"
                    INSERT INTO dbo.Users
                        (Username, PasswordHash, Role, FullName, Email, MobileNumber, Department, TwoFactorEnabled, AuthProvider, IsActive, EmailVerified, CreatedDate)
                    VALUES
                        (@Username, @PasswordHash, @Role, @FullName, @Email, @MobileNumber, @Department, @TwoFactorEnabled, 'Local', 1, 1, GETDATE());";

                DBConnection.ExecuteNonQuery(insertSql, new SqlParameter[]
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                    new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = role },
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email },
                    new SqlParameter("@MobileNumber", SqlDbType.NVarChar, 20) { Value = string.IsNullOrEmpty(mobile) ? (object)DBNull.Value : mobile },
                    new SqlParameter("@Department", SqlDbType.NVarChar, 60) { Value = string.IsNullOrEmpty(department) ? (object)DBNull.Value : department },
                    new SqlParameter("@TwoFactorEnabled", SqlDbType.Bit) { Value = enable2FA }
                });

                NotificationService.AddNotification(
                    "New Employee Added",
                    string.Format("Main Admin added {0} (@{1}) as {2}.", fullName, username, role),
                    "System",
                    "~/Admin/AdminPanel.aspx",
                    CurrentUserId
                );

                // Clear modal form inputs
                txtNewFullName.Text = string.Empty;
                txtNewUsername.Text = string.Empty;
                txtNewEmail.Text = string.Empty;
                txtNewMobile.Text = string.Empty;
                txtNewDepartment.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                chkNew2FA.Checked = false;
                ddlNewRole.SelectedValue = "Employee";

                ShowAlert(string.Format("Employee <strong>{0}</strong> (@{1}) added successfully as <strong>{2}</strong>. They can now sign in with their password or email code.", Server.HtmlEncode(fullName), Server.HtmlEncode(username), Server.HtmlEncode(role)), "success");
                LoadKpiStats();
                BindEmployeesGrid();
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to add employee: " + ex.Message, "danger");
            }
        }

        protected void GvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int targetUserId;
            if (!int.TryParse(e.CommandArgument.ToString(), out targetUserId)) return;

            try
            {
                DataTable dtTarget = DBConnection.ExecuteDataTable(
                    "SELECT UserID, Username, FullName, Role, Department, ISNULL(IsActive, 1) AS IsActive FROM dbo.Users WHERE UserID = @UserID",
                    new SqlParameter[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = targetUserId } }
                );

                if (dtTarget == null || dtTarget.Rows.Count == 0)
                {
                    ShowAlert("Employee record not found.", "warning");
                    return;
                }

                DataRow row = dtTarget.Rows[0];
                string targetUsername = row["Username"].ToString();
                string targetFullName = row["FullName"] != DBNull.Value ? row["FullName"].ToString() : targetUsername;
                string targetRole = row["Role"].ToString();

                // Prevent modifying/removing protected Main Admin or currently logged-in account
                if (IsProtectedAccount(targetUserId, targetRole))
                {
                    ShowAlert("Main Admin and your own active account are protected and cannot be modified or removed here.", "warning");
                    return;
                }

                if (e.CommandName == "ToggleStatus")
                {
                    bool currentlyActive = Convert.ToBoolean(row["IsActive"]);
                    bool newStatus = !currentlyActive;

                    DBConnection.ExecuteNonQuery(
                        "UPDATE dbo.Users SET IsActive = @IsActive WHERE UserID = @UserID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@IsActive", SqlDbType.Bit) { Value = newStatus },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = targetUserId }
                        }
                    );

                    string actionWord = newStatus ? "activated" : "suspended";
                    NotificationService.AddNotification(
                        "Employee Access Updated",
                        string.Format("Employee {0} (@{1}) was {2}.", targetFullName, targetUsername, actionWord),
                        "System",
                        "~/Admin/AdminPanel.aspx",
                        CurrentUserId
                    );

                    ShowAlert(string.Format("Employee <strong>{0}</strong> has been <strong>{1}</strong>.", Server.HtmlEncode(targetFullName), actionWord), newStatus ? "success" : "warning");
                    LoadKpiStats();
                    BindEmployeesGrid();
                }
                else if (e.CommandName == "RemoveEmployee")
                {
                    // Atomic removal preserving SupportTickets / TicketMessages audit records
                    using (SqlConnection con = DBConnection.GetConnection())
                    {
                        con.Open();
                        using (SqlTransaction trans = con.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand cmdReassignTickets = new SqlCommand("UPDATE dbo.SupportTickets SET CreatedByUserID = @AdminID WHERE CreatedByUserID = @TargetID", con, trans))
                                {
                                    cmdReassignTickets.Parameters.Add("@AdminID", SqlDbType.Int).Value = CurrentUserId;
                                    cmdReassignTickets.Parameters.Add("@TargetID", SqlDbType.Int).Value = targetUserId;
                                    cmdReassignTickets.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdReassignMsgs = new SqlCommand("UPDATE dbo.TicketMessages SET SenderUserID = @AdminID WHERE SenderUserID = @TargetID", con, trans))
                                {
                                    cmdReassignMsgs.Parameters.Add("@AdminID", SqlDbType.Int).Value = CurrentUserId;
                                    cmdReassignMsgs.Parameters.Add("@TargetID", SqlDbType.Int).Value = targetUserId;
                                    cmdReassignMsgs.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdClearNotif = new SqlCommand("DELETE FROM dbo.Notifications WHERE UserID = @TargetID", con, trans))
                                {
                                    cmdClearNotif.Parameters.Add("@TargetID", SqlDbType.Int).Value = targetUserId;
                                    cmdClearNotif.ExecuteNonQuery();
                                }

                                using (SqlCommand cmdDeleteUser = new SqlCommand("DELETE FROM dbo.Users WHERE UserID = @TargetID", con, trans))
                                {
                                    cmdDeleteUser.Parameters.Add("@TargetID", SqlDbType.Int).Value = targetUserId;
                                    cmdDeleteUser.ExecuteNonQuery();
                                }

                                trans.Commit();
                            }
                            catch
                            {
                                trans.Rollback();
                                throw;
                            }
                        }
                    }

                    NotificationService.AddNotification(
                        "Employee Removed",
                        string.Format("Employee {0} (@{1}) was permanently removed from the system.", targetFullName, targetUsername),
                        "System",
                        "~/Admin/AdminPanel.aspx",
                        CurrentUserId
                    );

                    ShowAlert(string.Format("Employee <strong>{0}</strong> (@{1}) has been permanently removed.", Server.HtmlEncode(targetFullName), Server.HtmlEncode(targetUsername)), "success");
                    LoadKpiStats();
                    BindEmployeesGrid();
                }
                else if (e.CommandName == "OpenEdit")
                {
                    hfEditUserId.Value = targetUserId.ToString();
                    litEditEmpName.Text = Server.HtmlEncode(targetFullName + " (@" + targetUsername + ")");
                    if (ddlEditRole.Items.FindByValue(targetRole) != null)
                    {
                        ddlEditRole.SelectedValue = targetRole;
                    }
                    else
                    {
                        ddlEditRole.SelectedValue = "Employee";
                    }
                    txtEditDepartment.Text = row["Department"] != DBNull.Value ? row["Department"].ToString() : string.Empty;
                    txtEditPassword.Text = string.Empty;

                    ScriptManager.RegisterStartupScript(this, GetType(), "showEditEmpModal",
                        "var m = new bootstrap.Modal(document.getElementById('editEmployeeModal')); m.show();", true);
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Operation failed: " + ex.Message, "danger");
            }
        }

        protected void BtnSaveEditEmp_Click(object sender, EventArgs e)
        {
            int targetUserId;
            if (!int.TryParse(hfEditUserId.Value, out targetUserId)) return;

            string newRole = ddlEditRole.SelectedValue;
            string newDept = txtEditDepartment.Text.Trim();
            string newPassword = txtEditPassword.Text;

            if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 6)
            {
                ShowAlert("New password must be at least 6 characters long.", "warning");
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(newPassword))
                {
                    string hash = DBConnection.ComputeSHA256Hash(newPassword);
                    DBConnection.ExecuteNonQuery(
                        "UPDATE dbo.Users SET Role = @Role, Department = @Department, PasswordHash = @PasswordHash WHERE UserID = @UserID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = newRole },
                            new SqlParameter("@Department", SqlDbType.NVarChar, 60) { Value = string.IsNullOrEmpty(newDept) ? (object)DBNull.Value : newDept },
                            new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = hash },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = targetUserId }
                        }
                    );
                }
                else
                {
                    DBConnection.ExecuteNonQuery(
                        "UPDATE dbo.Users SET Role = @Role, Department = @Department WHERE UserID = @UserID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = newRole },
                            new SqlParameter("@Department", SqlDbType.NVarChar, 60) { Value = string.IsNullOrEmpty(newDept) ? (object)DBNull.Value : newDept },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = targetUserId }
                        }
                    );
                }

                ShowAlert("Employee role and details updated successfully.", "success");
                LoadKpiStats();
                BindEmployeesGrid();
            }
            catch (Exception ex)
            {
                ShowAlert("Error updating employee: " + ex.Message, "danger");
            }
        }

        public bool IsProtectedAccount(int userId, string role)
        {
            if (userId == CurrentUserId) return true;
            if (string.Equals(role, "Main Admin", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "U";
            string[] parts = name.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
            return (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();
        }

        public string GetAvatarClass(string role)
        {
            if (string.Equals(role, "Main Admin", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                return "bg-dark text-warning";
            if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
                return "bg-primary bg-opacity-10 text-primary";
            return "bg-secondary bg-opacity-10 text-dark";
        }

        public string GetRoleBadgeHtml(string role)
        {
            if (string.Equals(role, "Main Admin", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                return "<span class='role-pill-main'><i class='bi bi-shield-fill-check me-1'></i>Main Admin</span>";
            if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
                return "<span class='role-pill-manager'><i class='bi bi-briefcase-fill me-1'></i>Manager</span>";
            return "<span class='role-pill-employee'><i class='bi bi-person-fill me-1'></i>" + Server.HtmlEncode(role) + "</span>";
        }

        private void ShowAlert(string message, string alertType)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = string.Format("alert alert-{0} alert-dismissible fade show", alertType);
            litAlertMessage.Text = message;
        }
    }
}
