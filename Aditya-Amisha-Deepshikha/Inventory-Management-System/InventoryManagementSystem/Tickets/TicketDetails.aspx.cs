using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem.Tickets
{
    public partial class TicketDetails : Page
    {
        private int TicketID
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (TicketID <= 0)
            {
                Response.Redirect("~/Tickets/SupportTickets.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadTicketDetails();
                LoadMessages();
            }
        }

        private void LoadTicketDetails()
        {
            try
            {
                string query = @"
                    SELECT t.TicketID, t.TicketNumber, t.Subject, t.Category, t.Priority, t.Status, t.CreatedDate, u.Username AS CreatorName
                    FROM dbo.SupportTickets t
                    INNER JOIN dbo.Users u ON t.CreatedByUserID = u.UserID
                    WHERE t.TicketID = @TicketID";

                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@TicketID", SqlDbType.Int) { Value = TicketID } };
                DataTable dt = DBConnection.ExecuteDataTable(query, p);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    litTicketNumber.Text = row["TicketNumber"].ToString();
                    litSubject.Text = Server.HtmlEncode(row["Subject"].ToString());
                    litCategory.Text = row["Category"].ToString();
                    litCreatedBy.Text = Server.HtmlEncode(row["CreatorName"].ToString());
                    litCreatedDate.Text = Convert.ToDateTime(row["CreatedDate"]).ToString("dd MMM yyyy, hh:mm tt");

                    string status = row["Status"].ToString();
                    lblStatusBadge.Text = status;
                    lblStatusBadge.CssClass = GetStatusBadgeClass(status);

                    string priority = row["Priority"].ToString();
                    lblPriorityBadge.Text = priority;
                    lblPriorityBadge.CssClass = GetPriorityBadgeClass(priority);

                    // Adjust Action Buttons based on status
                    btnSetInProgress.Visible = (status == "Open" || status == "Pending");
                    btnResolveTicket.Visible = (status == "Open" || status == "In Progress");
                    btnCloseTicket.Visible = (status != "Closed");
                    btnReopenTicket.Visible = (status == "Closed" || status == "Resolved");
                }
                else
                {
                    ShowAlert("Support ticket not found.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading ticket: " + ex.Message, "danger");
            }
        }

        private void LoadMessages()
        {
            try
            {
                string query = @"
                    SELECT m.MessageID, m.TicketID, m.SenderUserID, m.SenderRole, m.Message, m.CreatedDate, u.Username
                    FROM dbo.TicketMessages m
                    INNER JOIN dbo.Users u ON m.SenderUserID = u.UserID
                    WHERE m.TicketID = @TicketID
                    ORDER BY m.CreatedDate ASC, m.MessageID ASC";

                SqlParameter[] p = new SqlParameter[] { new SqlParameter("@TicketID", SqlDbType.Int) { Value = TicketID } };
                DataTable dt = DBConnection.ExecuteDataTable(query, p);

                rptMessages.DataSource = dt;
                rptMessages.DataBind();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading conversation thread: " + ex.Message, "danger");
            }
        }

        protected void BtnSetStatus_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            string newStatus = btn.CommandArgument;
            string username = Session["Username"].ToString();

            try
            {
                string query = "UPDATE dbo.SupportTickets SET Status = @Status, UpdatedDate = GETDATE(), LastRepliedBy = @Username WHERE TicketID = @TicketID";
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = newStatus },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@TicketID", SqlDbType.Int) { Value = TicketID }
                };

                DBConnection.ExecuteNonQuery(query, p);

                NotificationService.AddNotification(
                    "Ticket Status Changed",
                    string.Format("Ticket {0} status updated to \"{1}\" by {2}.", litTicketNumber.Text, newStatus, username),
                    "SupportTicket",
                    string.Format("~/Tickets/TicketDetails.aspx?id={0}", TicketID)
                );

                ShowAlert("Ticket status updated to " + newStatus + ".", "success");
                LoadTicketDetails();
            }
            catch (Exception ex)
            {
                ShowAlert("Error changing ticket status: " + ex.Message, "danger");
            }
        }

        protected void BtnSendReply_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string message = txtReplyMessage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            int userId = Convert.ToInt32(Session["UserID"]);
            string username = Session["Username"].ToString();
            string role = Session["Role"] != null ? Session["Role"].ToString() : "Admin";

            try
            {
                string msgQuery = @"
                    INSERT INTO dbo.TicketMessages (TicketID, SenderUserID, SenderRole, Message, CreatedDate)
                    VALUES (@TicketID, @UserID, @SenderRole, @Message, GETDATE());
                    UPDATE dbo.SupportTickets 
                    SET UpdatedDate = GETDATE(), 
                        LastRepliedBy = @Username,
                        Status = CASE WHEN Status = 'Resolved' THEN 'Open' ELSE Status END
                    WHERE TicketID = @TicketID;";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@TicketID", SqlDbType.Int) { Value = TicketID },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@SenderRole", SqlDbType.NVarChar, 20) { Value = role },
                    new SqlParameter("@Message", SqlDbType.NVarChar, -1) { Value = message },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username }
                };

                DBConnection.ExecuteNonQuery(msgQuery, p);

                NotificationService.AddNotification(
                    "New Reply on Support Ticket",
                    string.Format("{0} posted a response on Ticket {1}.", username, litTicketNumber.Text),
                    "SupportTicket",
                    string.Format("~/Tickets/TicketDetails.aspx?id={0}", TicketID)
                );

                txtReplyMessage.Text = string.Empty;
                ShowAlert("Response posted successfully.", "success");
                LoadTicketDetails();
                LoadMessages();
            }
            catch (Exception ex)
            {
                ShowAlert("Error submitting response: " + ex.Message, "danger");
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
