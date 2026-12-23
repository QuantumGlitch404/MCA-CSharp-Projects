namespace InventoryManagementSystem.Tickets {
    
    public partial class SupportTickets {
        
        protected global::System.Web.UI.WebControls.Panel pnlAlert;
        protected global::System.Web.UI.WebControls.Literal litAlertMessage;
        protected global::System.Web.UI.WebControls.Label lblTotalTickets;
        protected global::System.Web.UI.WebControls.Label lblOpenTickets;
        protected global::System.Web.UI.WebControls.Label lblInProgressTickets;
        protected global::System.Web.UI.WebControls.Label lblResolvedTickets;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.DropDownList ddlStatusFilter;
        protected global::System.Web.UI.WebControls.DropDownList ddlPriorityFilter;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.GridView gvTickets;
        protected global::System.Web.UI.WebControls.TextBox txtTicketSubject;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvSubject;
        protected global::System.Web.UI.WebControls.DropDownList ddlTicketCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlTicketPriority;
        protected global::System.Web.UI.WebControls.TextBox txtTicketDescription;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvDesc;
        protected global::System.Web.UI.WebControls.Button btnSubmitTicket;
    }
}
