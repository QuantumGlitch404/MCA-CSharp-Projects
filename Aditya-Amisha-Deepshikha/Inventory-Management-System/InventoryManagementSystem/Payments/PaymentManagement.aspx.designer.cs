namespace InventoryManagementSystem.Payments {
    
    public partial class PaymentManagement {
        
        protected global::System.Web.UI.WebControls.HiddenField hfRazorpayOrderId;
        protected global::System.Web.UI.WebControls.HiddenField hfRazorpayPaymentId;
        protected global::System.Web.UI.WebControls.HiddenField hfRazorpaySignature;
        protected global::System.Web.UI.WebControls.HiddenField hfPaymentOutcome;
        protected global::System.Web.UI.WebControls.HiddenField hfSelectedMethod;
        protected global::System.Web.UI.WebControls.Button btnProcessVerifiedPayment;
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Label lblTotalSettled;
        protected global::System.Web.UI.WebControls.Label lblTotalCount;
        protected global::System.Web.UI.WebControls.Label lblSuccessRate;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlStatusFilter;
        protected global::System.Web.UI.WebControls.DropDownList ddlMethodFilter;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.GridView gvPayments;
        protected global::System.Web.UI.WebControls.DropDownList ddlLinkSale;
        protected global::System.Web.UI.WebControls.TextBox modalCustomerName;
        protected global::System.Web.UI.WebControls.TextBox modalCustomerEmail;
        protected global::System.Web.UI.WebControls.TextBox modalCustomerContact;
        protected global::System.Web.UI.WebControls.TextBox modalAmount;
        protected global::System.Web.UI.WebControls.DropDownList modalPaymentMethod;
        protected global::System.Web.UI.WebControls.TextBox modalNotes;
    }
}
