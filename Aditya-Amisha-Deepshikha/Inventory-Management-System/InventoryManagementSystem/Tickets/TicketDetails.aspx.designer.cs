namespace InventoryManagementSystem.Tickets {
    
    public partial class TicketDetails {
        
        protected global::System.Web.UI.WebControls.Button btnSetInProgress;
        protected global::System.Web.UI.WebControls.Button btnResolveTicket;
        protected global::System.Web.UI.WebControls.Button btnCloseTicket;
        protected global::System.Web.UI.WebControls.Button btnReopenTicket;
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Literal litTicketNumber;
        protected global::System.Web.UI.WebControls.Label lblStatusBadge;
        protected global::System.Web.UI.WebControls.Label lblPriorityBadge;
        protected global::System.Web.UI.WebControls.Literal litCategory;
        protected global::System.Web.UI.WebControls.Literal litSubject;
        protected global::System.Web.UI.WebControls.Literal litCreatedBy;
        protected global::System.Web.UI.WebControls.Literal litCreatedDate;
        protected global::System.Web.UI.WebControls.Repeater rptMessages;
        protected global::System.Web.UI.WebControls.TextBox txtReplyMessage;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvReply;
        protected global::System.Web.UI.WebControls.Button btnSendReply;
    }
}
