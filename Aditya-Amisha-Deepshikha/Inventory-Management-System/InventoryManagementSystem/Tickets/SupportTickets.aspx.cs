using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem.Tickets
{
    public partial class SupportTickets : Page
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
                LoadTickets();
                LoadTicketStats();
            }
        }

        private void LoadTicketStats()
        {
            try
            {
                string query = @"
                    SELECT 
                        COUNT(TicketID) AS TotalTickets,
                        COUNT(CASE WHEN Status = 'Open' THEN 1 END) AS OpenTickets,
                        COUNT(CASE WHEN Status = 'In Progress' THEN 1 END) AS InProgressTickets,
                        COUNT(CASE WHEN Status IN ('Resolved', 'Closed') THEN 1 END) AS ResolvedTickets
                    FROM dbo.SupportTickets;";

                DataTable dt = DBConnection.ExecuteDataTable(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTotalTickets.Text = row["TotalTickets"].ToString();
                    lblOpenTickets.Text = row["OpenTickets"].ToString();
                    lblInProgressTickets.Text = row["InProgressTickets"].ToString();
                    lblResolvedTickets.Text = row["ResolvedTickets"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading ticket statistics: " + ex.Message, "danger");
            }
        }

        private void LoadTickets()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string status = ddlStatusFilter.SelectedValue;
                string priority = ddlPriorityFilter.SelectedValue;

                string query = @"
                    SELECT TicketID, TicketNumber, Subject, Category, Priority, Status, CreatedDate, LastRepliedBy
                    FROM dbo.SupportTickets
                    WHERE (@Search = '' OR TicketNumber LIKE '%' + @Search + '%' OR Subject LIKE '%' + @Search + '%')
                      AND (@Status = 'All' OR Status = @Status)
                      AND (@Priority = 'All' OR Priority = @Priority)
                    ORDER BY UpdatedDate DESC, TicketID DESC;";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = search },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = status },
                    new SqlParameter("@Priority", SqlDbType.NVarChar, 20) { Value = priority }
                };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                gvTickets.DataSource = dt;
                gvTickets.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading support tickets: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected void BtnSubmitTicket_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int userId = Convert.ToInt32(Session["UserID"]);
            string username = Session["Username"].ToString();
            string role = Session["Role"] != null ? Session["Role"].ToString() : "Admin";

            string subject = txtTicketSubject.Text.Trim();
            string category = ddlTicketCategory.SelectedValue;
            string priority = ddlTicketPriority.SelectedValue;
            string description = txtTicketDescription.Text.Trim();

            // Generate automatic Ticket Number: TKT-YYYYMM-XXXX
            string ticketNumber = "TKT-" + new Random().Next(1000, 9999);

            try
            {
                // Insert into dbo.SupportTickets
                string ticketQuery = @"
                    INSERT INTO dbo.SupportTickets (TicketNumber, Subject, Category, Priority, Status, CreatedByUserID, CreatedDate, UpdatedDate, LastRepliedBy)
                    VALUES (@TicketNumber, @Subject, @Category, @Priority, 'Open', @UserID, GETDATE(), GETDATE(), @Username);
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] pTicket = new SqlParameter[]
                {
                    new SqlParameter("@TicketNumber", SqlDbType.NVarChar, 50) { Value = ticketNumber },
                    new SqlParameter("@Subject", SqlDbType.NVarChar, 200) { Value = subject },
                    new SqlParameter("@Category", SqlDbType.NVarChar, 50) { Value = category },
                    new SqlParameter("@Priority", SqlDbType.NVarChar, 20) { Value = priority },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username }
                };

                int newTicketId = Convert.ToInt32(DBConnection.ExecuteScalar(ticketQuery, pTicket));

                // Insert initial message into dbo.TicketMessages
                string msgQuery = @"
                    INSERT INTO dbo.TicketMessages (TicketID, SenderUserID, SenderRole, Message, CreatedDate)
                    VALUES (@TicketID, @UserID, @SenderRole, @Message, GETDATE());";

                SqlParameter[] pMsg = new SqlParameter[]
                {
                    new SqlParameter("@TicketID", SqlDbType.Int) { Value = newTicketId },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@SenderRole", SqlDbType.NVarChar, 20) { Value = role },
                    new SqlParameter("@Message", SqlDbType.NVarChar, -1) { Value = description }
                };

                DBConnection.ExecuteNonQuery(msgQuery, pMsg);

                // Add in-app notification
                NotificationService.AddNotification(
                    "New Support Ticket Created",
                    string.Format("Ticket {0} \"{1}\" has been opened by {2}.", ticketNumber, subject, username),
                    "SupportTicket",
                    string.Format("~/Tickets/TicketDetails.aspx?id={0}", newTicketId)
                );

                txtTicketSubject.Text = string.Empty;
                txtTicketDescription.Text = string.Empty;

                ShowAlert(string.Format("Support Ticket <strong>{0}</strong> created successfully!", ticketNumber), "success");
                LoadTickets();
                LoadTicketStats();
            }
            catch (Exception ex)
            {
                ShowAlert("Failed to create ticket: " + ex.Message, "danger");
            }
        }

        public string GetPriorityBadgeClass(string priority)
        {
            switch (priority)
            {
                case "Urgent": return "badge bg-danger";
                case "High": return "badge bg-warning text-dark";
                case "Medium": return "badge bg-primary";
                case "Low": return "badge bg-secondary";
                default: return "badge bg-light text-dark border";
            }
        }

        public string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "Open": return "badge bg-danger";
                case "In Progress": return "badge bg-warning text-dark";
                case "Pending": return "badge bg-info text-dark";
                case "Resolved": return "badge bg-success";
                case "Closed": return "badge bg-secondary";
                default: return "badge bg-light text-dark border";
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
