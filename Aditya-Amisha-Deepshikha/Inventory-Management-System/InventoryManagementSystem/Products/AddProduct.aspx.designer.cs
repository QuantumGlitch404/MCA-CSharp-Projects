namespace InventoryManagementSystem.Products
{
    public partial class AddProduct
    {
        protected global::System.Web.UI.WebControls.Literal litBreadcrumbAction;
        protected global::System.Web.UI.WebControls.Literal litFormTitle;
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.TextBox txtProductName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvProductName;
        protected global::System.Web.UI.WebControls.DropDownList ddlCategory;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlSupplier;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSupplier;
        protected global::System.Web.UI.WebControls.TextBox txtQuantity;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvQuantity;
        protected global::System.Web.UI.WebControls.RangeValidator rvQuantity;
        protected global::System.Web.UI.WebControls.TextBox txtMinStock;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvMinStock;
        protected global::System.Web.UI.WebControls.RangeValidator rvMinStock;
        protected global::System.Web.UI.WebControls.TextBox txtPurchasePrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPurchasePrice;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revPurchasePrice;
        protected global::System.Web.UI.WebControls.TextBox txtSellingPrice;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSellingPrice;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revSellingPrice;
        protected global::System.Web.UI.WebControls.Button btnSaveProduct;
    }
}
