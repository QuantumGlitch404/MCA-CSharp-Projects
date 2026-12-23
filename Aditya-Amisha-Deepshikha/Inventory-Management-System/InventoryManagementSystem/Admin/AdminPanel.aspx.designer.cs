namespace InventoryManagementSystem.Admin {
    
    public partial class AdminPanel {
        
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Label lblTotalUsers;
        protected global::System.Web.UI.WebControls.Label lblAdminCount;
        protected global::System.Web.UI.WebControls.Label lblActiveEmployees;
        protected global::System.Web.UI.WebControls.Label lblSuspendedCount;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlRoleFilter;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Button btnReset;
        protected global::System.Web.UI.WebControls.Label lblShownCount;
        protected global::System.Web.UI.WebControls.GridView gvEmployees;
        
        // Add Employee Modal
        protected global::System.Web.UI.WebControls.TextBox txtNewFullName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewFullName;
        protected global::System.Web.UI.WebControls.TextBox txtNewUsername;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewUsername;
        protected global::System.Web.UI.WebControls.TextBox txtNewEmail;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewEmail;
        protected global::System.Web.UI.WebControls.TextBox txtNewMobile;
        protected global::System.Web.UI.WebControls.DropDownList ddlNewRole;
        protected global::System.Web.UI.WebControls.TextBox txtNewDepartment;
        protected global::System.Web.UI.WebControls.TextBox txtNewPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewPassword;
        protected global::System.Web.UI.WebControls.CheckBox chkNew2FA;
        protected global::System.Web.UI.WebControls.Button btnCreateEmployee;
        
        // Edit Employee Modal
        protected global::System.Web.UI.WebControls.HiddenField hfEditUserId;
        protected global::System.Web.UI.WebControls.Literal litEditEmpName;
        protected global::System.Web.UI.WebControls.DropDownList ddlEditRole;
        protected global::System.Web.UI.WebControls.TextBox txtEditDepartment;
        protected global::System.Web.UI.WebControls.TextBox txtEditPassword;
        protected global::System.Web.UI.WebControls.Button btnSaveEditEmp;
    }
}
