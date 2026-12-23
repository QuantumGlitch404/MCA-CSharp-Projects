namespace InventoryManagementSystem.Reports
{
    public partial class LowStock
    {
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Label lblTotalAlerts;
        protected global::System.Web.UI.WebControls.Label lblOutOfStockCount;
        protected global::System.Web.UI.WebControls.Label lblLowStockCount;
        protected global::System.Web.UI.WebControls.Label lblEstRestockCost;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlSeverityFilter;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Button btnReset;
        protected global::System.Web.UI.WebControls.Label lblItemCountBadge;
        protected global::System.Web.UI.WebControls.GridView gvLowStock;
    }
}
