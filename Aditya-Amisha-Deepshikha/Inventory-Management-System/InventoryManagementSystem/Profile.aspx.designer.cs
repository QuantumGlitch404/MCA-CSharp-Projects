namespace InventoryManagementSystem {
    
    public partial class Profile {
        
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Image imgProfile;
        protected global::System.Web.UI.WebControls.Panel pnlAvatarPlaceholder;
        protected global::System.Web.UI.WebControls.Literal litProfileFullName;
        protected global::System.Web.UI.WebControls.Literal litProfileUsername;
        protected global::System.Web.UI.WebControls.Literal litProfileRole;
        protected global::System.Web.UI.WebControls.Literal litAuthProvider;
        protected global::System.Web.UI.WebControls.Literal litCreatedDate;
        protected global::System.Web.UI.WebControls.Literal litLastLogin;
        protected global::System.Web.UI.WebControls.Literal litLastIP;
        protected global::System.Web.UI.WebControls.Literal lit2FAStatusText;
        protected global::System.Web.UI.WebControls.FileUpload fuProfileImage;
        protected global::System.Web.UI.WebControls.Button btnUploadPhoto;
        protected global::System.Web.UI.WebControls.TextBox txtFullName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvFullName;
        protected global::System.Web.UI.WebControls.TextBox txtMobileNumber;
        protected global::System.Web.UI.WebControls.TextBox txtEmail;
        protected global::System.Web.UI.WebControls.Literal litEmailVerifiedBadge;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvEmail;
        protected global::System.Web.UI.WebControls.Button btnSaveProfile;
        protected global::System.Web.UI.WebControls.Label lbl2FABadge;
        protected global::System.Web.UI.WebControls.Button btnToggle2FA;
        protected global::System.Web.UI.WebControls.Literal lit2FAExpl;
        protected global::System.Web.UI.WebControls.TextBox txtCurrentPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvCurrentPassword;
        protected global::System.Web.UI.WebControls.TextBox txtNewPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvNewPassword;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmNewPassword;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvConfirmNewPassword;
        protected global::System.Web.UI.WebControls.CompareValidator cvPasswords;
        protected global::System.Web.UI.WebControls.Button btnUpdatePassword;
    }
}
