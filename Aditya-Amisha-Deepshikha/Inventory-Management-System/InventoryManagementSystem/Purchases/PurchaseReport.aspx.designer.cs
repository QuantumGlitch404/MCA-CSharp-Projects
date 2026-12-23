namespace InventoryManagementSystem.Purchases
{
    public partial class PurchaseReport
    {
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Label lblKpiTotalOrders;
        protected global::System.Web.UI.WebControls.Label lblKpiTotalUnits;
        protected global::System.Web.UI.WebControls.Label lblKpiTotalExpense;
        protected global::System.Web.UI.WebControls.DropDownList ddlSupplierFilter;
        protected global::System.Web.UI.WebControls.TextBox txtFromDate;
        protected global::System.Web.UI.WebControls.TextBox txtToDate;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Button btnReset;
        protected global::System.Web.UI.WebControls.Panel pnlPurchaseDetail;
        protected global::System.Web.UI.WebControls.Literal litDetailPONumber;
        protected global::System.Web.UI.WebControls.LinkButton btnCloseDetail;
        protected global::System.Web.UI.WebControls.Literal litDetailSupplier;
        protected global::System.Web.UI.WebControls.Literal litDetailDate;
        protected global::System.Web.UI.WebControls.Literal litDetailTotal;
        protected global::System.Web.UI.WebControls.GridView gvDetailItems;
        protected global::System.Web.UI.WebControls.Label lblRecordCount;
        protected global::System.Web.UI.WebControls.GridView gvPurchases;
    }
}
