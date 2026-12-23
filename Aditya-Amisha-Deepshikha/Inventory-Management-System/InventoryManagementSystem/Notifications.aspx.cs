using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InventoryManagementSystem
{
    public partial class Notifications : Page
    {
        private string CurrentFilter
        {
            get { return ViewState["NotifFilter"] != null ? ViewState["NotifFilter"].ToString() : "All"; }
            set { ViewState["NotifFilter"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized");
                return;
            }

            if (!IsPostBack)
            {
                LoadNotifications();
            }
        }

        private void LoadNotifications()
        {
            try
            {
                int? userId = Session["UserID"] != null ? (int?)Convert.ToInt32(Session["UserID"]) : null;
                litUnreadCount.Text = NotificationService.GetUnreadCount(userId).ToString();

                DataTable dt = NotificationService.GetAllNotifications(userId, CurrentFilter);
                if (dt != null && dt.Rows.Count > 0)
                {
                    rptNotifications.DataSource = dt;
                    rptNotifications.DataBind();
                    pnlNoNotifications.Visible = false;
                }
                else
                {
                    rptNotifications.DataSource = null;
                    rptNotifications.DataBind();
                    pnlNoNotifications.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading notifications: " + ex.Message, "danger");
            }
        }

        protected void BtnFilter_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;
            if (btn != null)
            {
                CurrentFilter = btn.CommandArgument;

                // Reset filter styles
                btnFilterAll.CssClass = "btn btn-sm btn-outline-secondary";
                btnFilterStock.CssClass = "btn btn-sm btn-outline-secondary";
                btnFilterSales.CssClass = "btn btn-sm btn-outline-secondary";
                btnFilterPurchases.CssClass = "btn btn-sm btn-outline-secondary";
                btnFilterPayments.CssClass = "btn btn-sm btn-outline-secondary";
                btnFilterTickets.CssClass = "btn btn-sm btn-outline-secondary";

                btn.CssClass = "btn btn-sm btn-primary";

                LoadNotifications();
            }
        }

        protected void RptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "MarkRead")
            {
                int notifId = Convert.ToInt32(e.CommandArgument);
                NotificationService.MarkAsRead(notifId);
                LoadNotifications();
            }
        }

        protected void BtnMarkAllRead_Click(object sender, EventArgs e)
        {
            int? userId = Session["UserID"] != null ? (int?)Convert.ToInt32(Session["UserID"]) : null;
            NotificationService.MarkAllAsRead(userId);
            LoadNotifications();
            ShowAlert("All notifications have been marked as read.", "success");
        }

        protected void BtnClearRead_Click(object sender, EventArgs e)
        {
            int? userId = Session["UserID"] != null ? (int?)Convert.ToInt32(Session["UserID"]) : null;
            NotificationService.ClearReadNotifications(userId);
            LoadNotifications();
            ShowAlert("Read notifications cleared successfully.", "info");
        }

        public string GetIconClass(string type)
        {
            switch (type)
            {
                case "OutOfStock":
                case "LowStock":
                    return "bi bi-exclamation-triangle-fill";
                case "PaymentSuccess":
                    return "bi bi-cash-coin";
                case "PaymentFailure":
                    return "bi bi-x-circle-fill";
                case "Purchase":
                    return "bi bi-cart-check-fill";
                case "Sale":
                    return "bi bi-bag-check-fill";
                case "SupportTicket":
                    return "bi bi-headset";
                default:
                    return "bi bi-info-circle-fill";
            }
        }

        public string GetIconBgClass(string type)
        {
            switch (type)
            {
                case "OutOfStock":
                    return "bg-danger text-white";
                case "LowStock":
                    return "bg-warning text-dark";
                case "PaymentSuccess":
                    return "bg-success text-white";
                case "PaymentFailure":
                    return "bg-danger text-white";
                case "Purchase":
                    return "bg-primary text-white";
                case "Sale":
                    return "bg-info text-dark";
                case "SupportTicket":
                    return "bg-purple text-white";
                default:
                    return "bg-secondary text-white";
            }
        }

        public string GetTypeBadgeClass(string type)
        {
            switch (type)
            {
                case "OutOfStock": return "bg-danger";
                case "LowStock": return "bg-warning text-dark";
                case "PaymentSuccess": return "bg-success";
                case "PaymentFailure": return "bg-danger";
                case "Purchase": return "bg-primary";
                case "Sale": return "bg-info text-dark";
                case "SupportTicket": return "bg-purple text-white";
                default: return "bg-secondary";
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
