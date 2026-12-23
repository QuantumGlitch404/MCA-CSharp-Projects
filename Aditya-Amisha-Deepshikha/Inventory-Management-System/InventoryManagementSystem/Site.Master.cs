using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace InventoryManagementSystem
{
    public partial class Site : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Security Check: Enforce session authentication for all pages using this Master Page
            if (Session["Username"] == null || Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx?msg=unauthorized", true);
                return;
            }

            if (!IsPostBack)
            {
                string username = Session["Username"].ToString();
                string role = Session["Role"] != null ? Session["Role"].ToString() : "Admin";
                string fullName = Session["FullName"] != null ? Session["FullName"].ToString() : username;

                litLoggedUser.Text = fullName;
                litLoggedRole.Text = role;
                litTopUser.Text = fullName;
                litDropdownUserRole.Text = role.ToUpper() + " (" + username + ")";

                // Show Admin Panel menu strictly for Main Admin / Admin accounts
                bool isMainAdmin = string.Equals(role, "Main Admin", StringComparison.OrdinalIgnoreCase) ||
                                   string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
                menuAdminPanel.Visible = isMainAdmin;

                LoadLowStockBadgeCount();
                LoadNotificationBadgeAndList();
                HighlightActiveMenu();
            }
        }

        private void LoadLowStockBadgeCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM dbo.Products WHERE Quantity <= MinimumStock";
                int lowStockCount = Convert.ToInt32(DBConnection.ExecuteScalar(query));
                if (lowStockCount > 0)
                {
                    lblTopLowStockBadge.Text = lowStockCount.ToString();
                    lblTopLowStockBadge.Visible = true;

                    lblSidebarLowStockBadge.Text = lowStockCount.ToString();
                    lblSidebarLowStockBadge.Visible = true;
                }
                else
                {
                    lblTopLowStockBadge.Visible = false;
                    lblSidebarLowStockBadge.Visible = false;
                }
            }
            catch
            {
                lblTopLowStockBadge.Visible = false;
                lblSidebarLowStockBadge.Visible = false;
            }
        }

        private void LoadNotificationBadgeAndList()
        {
            try
            {
                int? userId = Session["UserID"] != null ? (int?)Convert.ToInt32(Session["UserID"]) : null;
                int unreadCount = NotificationService.GetUnreadCount(userId);

                if (unreadCount > 0)
                {
                    lblTopNotifBadge.Text = unreadCount > 99 ? "99+" : unreadCount.ToString();
                    lblTopNotifBadge.Visible = true;

                    lblSidebarNotifBadge.Text = unreadCount.ToString();
                    lblSidebarNotifBadge.Visible = true;
                }
                else
                {
                    lblTopNotifBadge.Visible = false;
                    lblSidebarNotifBadge.Visible = false;
                }

                DataTable dtNotifs = NotificationService.GetRecentNotifications(5, userId);
                if (dtNotifs != null && dtNotifs.Rows.Count > 0)
                {
                    rptTopNotifications.DataSource = dtNotifs;
                    rptTopNotifications.DataBind();
                    pnlNoNotifs.Visible = false;
                }
                else
                {
                    rptTopNotifications.DataSource = null;
                    rptTopNotifications.DataBind();
                    pnlNoNotifs.Visible = true;
                }
            }
            catch
            {
                lblTopNotifBadge.Visible = false;
                lblSidebarNotifBadge.Visible = false;
                pnlNoNotifs.Visible = true;
            }
        }

        protected void BtnMarkAllReadTop_Click(object sender, EventArgs e)
        {
            int? userId = Session["UserID"] != null ? (int?)Convert.ToInt32(Session["UserID"]) : null;
            NotificationService.MarkAllAsRead(userId);
            LoadNotificationBadgeAndList();
        }

        public string GetNotificationIcon(string type)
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

        public string GetNotificationIconClass(string type)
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

        private void HighlightActiveMenu()
        {
            string currentPath = Request.AppRelativeCurrentExecutionFilePath.ToLower();

            if (currentPath.Contains("dashboard")) menuDashboard.Attributes["class"] = "active";
            else if (currentPath.Contains("product")) menuProducts.Attributes["class"] = "active";
            else if (currentPath.Contains("supplier")) menuSuppliers.Attributes["class"] = "active";
            else if (currentPath.Contains("addpurchase") || currentPath.Contains("purchasereport")) menuPurchases.Attributes["class"] = "active";
            else if (currentPath.Contains("addsale") || currentPath.Contains("salesreport")) menuSales.Attributes["class"] = "active";
            else if (currentPath.Contains("stockmanagement")) menuStockManagement.Attributes["class"] = "active";
            else if (currentPath.Contains("lowstock")) menuLowStock.Attributes["class"] = "active";
            else if (currentPath.Contains("aiassistant")) menuAIAssistant.Attributes["class"] = "active";
            else if (currentPath.Contains("paymentmanagement")) menuPayments.Attributes["class"] = "active";
            else if (currentPath.Contains("receipt")) menuReceipts.Attributes["class"] = "active";
            else if (currentPath.Contains("notification")) menuNotifications.Attributes["class"] = "active";
            else if (currentPath.Contains("ticket")) menuTickets.Attributes["class"] = "active";
            else if (currentPath.Contains("stockreport") || currentPath.Contains("monthlyreport")) menuReports.Attributes["class"] = "active";
            else if (currentPath.Contains("import")) menuImport.Attributes["class"] = "active";
            else if (currentPath.Contains("export")) menuExport.Attributes["class"] = "active";
            else if (currentPath.Contains("adminpanel")) menuAdminPanel.Attributes["class"] = "active";
            else if (currentPath.Contains("profile")) menuProfile.Attributes["class"] = "active";
            else if (currentPath.Contains("settings")) menuSettings.Attributes["class"] = "active";
        }

        protected void BtnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx?action=logout", true);
        }
    }
}
