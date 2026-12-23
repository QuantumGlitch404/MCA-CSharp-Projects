namespace InventoryManagementSystem.Sales
{
    public partial class AddSale
    {
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.TextBox txtCustomerName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCustomerName;
        protected global::System.Web.UI.WebControls.TextBox txtCustomerContact;
        protected global::System.Web.UI.WebControls.TextBox txtSaleDate;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSaleDate;
        protected global::System.Web.UI.WebControls.DropDownList ddlProduct;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvProduct;
        protected global::System.Web.UI.WebControls.Label lblStockStatusBadge;
        protected global::System.Web.UI.WebControls.TextBox txtQuantity;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvQuantity;
        protected global::System.Web.UI.WebControls.RangeValidator rvQuantity;
        protected global::System.Web.UI.WebControls.TextBox txtSellingPrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSellingPrice;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revSellingPrice;
        protected global::System.Web.UI.WebControls.Button btnAddSaleItem;
        protected global::System.Web.UI.WebControls.LinkButton btnClearAllSaleItems;
        protected global::System.Web.UI.WebControls.GridView gvSaleItems;
        protected global::System.Web.UI.WebControls.Label lblTotalSaleItems;
        protected global::System.Web.UI.WebControls.Label lblTotalUnitsSold;
        protected global::System.Web.UI.WebControls.Label lblGrandBillTotal;
        protected global::System.Web.UI.WebControls.Button btnCompleteSale;
    }
}
