namespace InventoryManagementSystem.Purchases
{
    public partial class AddPurchase
    {
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.DropDownList ddlSupplier;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSupplier;
        protected global::System.Web.UI.WebControls.TextBox txtPurchaseDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPurchaseDate;
        protected global::System.Web.UI.WebControls.TextBox txtRemarks;
        protected global::System.Web.UI.WebControls.DropDownList ddlProduct;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvProduct;
        protected global::System.Web.UI.WebControls.Label lblCurrentStockHint;
        protected global::System.Web.UI.WebControls.TextBox txtItemQuantity;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvItemQuantity;
        protected global::System.Web.UI.WebControls.RangeValidator rvItemQuantity;
        protected global::System.Web.UI.WebControls.TextBox txtItemPrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvItemPrice;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revItemPrice;
        protected global::System.Web.UI.WebControls.Button btnAddItem;
        protected global::System.Web.UI.WebControls.LinkButton btnClearAllItems;
        protected global::System.Web.UI.WebControls.GridView gvPurchaseItems;
        protected global::System.Web.UI.WebControls.Label lblTotalLineItems;
        protected global::System.Web.UI.WebControls.Label lblTotalPhysicalUnits;
        protected global::System.Web.UI.WebControls.Label lblGrandTotal;
        protected global::System.Web.UI.WebControls.Button btnSavePurchase;
    }
}
