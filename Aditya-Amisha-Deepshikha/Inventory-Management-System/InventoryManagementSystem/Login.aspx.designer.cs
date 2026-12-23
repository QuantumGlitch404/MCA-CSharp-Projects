namespace InventoryManagementSystem {
    
    public partial class Login {
        
        protected global::System.Web.UI.HtmlControls.HtmlForm form1;
        protected global::System.Web.UI.WebControls.HiddenField hfGoogleCredential;
        protected global::System.Web.UI.WebControls.HiddenField hfActiveTab;
        protected global::System.Web.UI.WebControls.Button btnGooglePostBack;
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        
        // Tab 1: Password Login
        protected global::System.Web.UI.WebControls.TextBox txtUsername;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvUsername;
        protected global::System.Web.UI.WebControls.TextBox txtPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvPassword;
        protected global::System.Web.UI.WebControls.CheckBox chkRequire2FA;
        protected global::System.Web.UI.WebControls.CheckBox chkRememberMe;
        protected global::System.Web.UI.WebControls.Button btnLogin;
        
        // Tab 2: Login with Mail
        protected global::System.Web.UI.WebControls.TextBox txtEmailLogin;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEmailLogin;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator revEmailLogin;
        protected global::System.Web.UI.WebControls.CheckBox chkRememberMeEmail;
        protected global::System.Web.UI.WebControls.Button btnSendEmailOtp;
    }
}
