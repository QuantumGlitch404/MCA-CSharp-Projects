namespace InventoryManagementSystem.Stock {
    
    public partial class StockManagement {
        
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Label lblTotalUnits;
        protected global::System.Web.UI.WebControls.Label lblTotalValuation;
        protected global::System.Web.UI.WebControls.Label lblLowStockCount;
        protected global::System.Web.UI.WebControls.Label lblOutOfStockCount;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlStockStatus;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.GridView gvStock;
        protected global::System.Web.UI.WebControls.DropDownList ddlAdjustProduct;
        protected global::System.Web.UI.WebControls.DropDownList ddlAdjustType;
        protected global::System.Web.UI.WebControls.TextBox txtAdjustQuantity;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvAdjustQty;
        protected global::System.Web.UI.WebControls.TextBox txtAdjustReason;
        protected global::System.Web.UI.WebControls.Button btnApplyAdjustment;
    }
}
