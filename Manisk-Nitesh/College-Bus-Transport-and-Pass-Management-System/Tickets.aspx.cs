using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
public partial class Tickets:PortalPage
{
    protected void Page_Load(object sender,EventArgs e){if(!IsPostBack)Bind();}
    private void Bind()
    {
        gvTickets.DataSource=Db.Table(@"SELECT TOP 100 t.TicketId,t.Subject,t.Status,t.CreatedAt,u.Username
           FROM dbo.SupportTickets t JOIN dbo.Users u ON u.UserId=t.UserId
           WHERE @admin=1 OR t.UserId=@id ORDER BY t.CreatedAt DESC",
           Db.P("@admin",AccountService.IsAdmin),Db.P("@id",AccountService.CurrentUserId));gvTickets.DataBind();
    }
    protected void btnCreate_Click(object sender,EventArgs e)
    {
        try
        {
            int id=Convert.ToInt32(Db.Scalar(@"INSERT dbo.SupportTickets(UserId,Subject,Description)
                OUTPUT INSERTED.TicketId VALUES(@u,@sub,@desc)",Db.P("@u",AccountService.CurrentUserId),
                Db.P("@sub",Input.Required(txtSubject.Text,"Subject",160)),Db.P("@desc",Input.Required(txtDescription.Text,"Description",1500))));
            NotificationsService.Admins("New support ticket","Ticket #"+id+" has been opened.");
            txtSubject.Text="";txtDescription.Text="";Bind();Input.Message(lblMessage,"Ticket #"+id+" submitted.",false);
        }
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
    }
    private DataRow Selected(int id)
    {
        var t=Db.Table("SELECT TicketId,UserId,Subject,Status FROM dbo.SupportTickets WHERE TicketId=@ticket AND (@admin=1 OR UserId=@u)",
           Db.P("@ticket",id),Db.P("@admin",AccountService.IsAdmin),Db.P("@u",AccountService.CurrentUserId));
        return t.Rows.Count==1?t.Rows[0]:null;
    }
    protected void gvTickets_RowCommand(object sender,GridViewCommandEventArgs e)
    {
        if(e.CommandName!="ViewTicket")return;
        int id;if(!Int32.TryParse(Convert.ToString(e.CommandArgument),out id))return;Show(id);
    }
    private void Show(int id)
    {
        var r=Selected(id);if(r==null)return;
        hidTicket.Value=id.ToString();pnlReply.Visible=true;pnlAdminState.Visible=AccountService.IsAdmin;
        litTicketTitle.Text=HttpUtility.HtmlEncode("Ticket #"+id+" - "+Convert.ToString(r["Subject"]));
        if(AccountService.IsAdmin)ddlStatus.SelectedValue=Convert.ToString(r["Status"]);
        gvReplies.DataSource=Db.Table(@"SELECT rep.Message,rep.CreatedAt,u.Username FROM dbo.TicketReplies rep
           JOIN dbo.Users u ON u.UserId=rep.UserId WHERE rep.TicketId=@ticket ORDER BY rep.CreatedAt",
           Db.P("@ticket",id));gvReplies.DataBind();
    }
    protected void btnReply_Click(object sender,EventArgs e)
    {
        int id;if(!Int32.TryParse(hidTicket.Value,out id))return;
        var row=Selected(id);if(row==null){Input.Message(lblReply,"Ticket not accessible.",true);return;}
        try
        {
            string message=(txtReply.Text??"").Trim();
            if(message.Length>1200)throw new ArgumentException("Reply must be at most 1200 characters.");
            if(!AccountService.IsAdmin && message.Length==0)throw new ArgumentException("Enter a reply.");
            using(var conn=Db.Open())using(var tx=conn.BeginTransaction())
            {
                if(message.Length>0)
                using(var cmd=new System.Data.SqlClient.SqlCommand("INSERT dbo.TicketReplies(TicketId,UserId,Message) VALUES(@id,@user,@message)",conn,tx))
                {cmd.Parameters.AddWithValue("@id",id);cmd.Parameters.AddWithValue("@user",AccountService.CurrentUserId);cmd.Parameters.AddWithValue("@message",message);cmd.ExecuteNonQuery();}
                using(var cmd=new System.Data.SqlClient.SqlCommand("UPDATE dbo.SupportTickets SET Status=@status,UpdatedAt=SYSUTCDATETIME() WHERE TicketId=@id",conn,tx))
                {cmd.Parameters.AddWithValue("@id",id);cmd.Parameters.AddWithValue("@status",AccountService.IsAdmin?ddlStatus.SelectedValue:Convert.ToString(row["Status"]));cmd.ExecuteNonQuery();}
                tx.Commit();
            }
            int owner=Convert.ToInt32(row["UserId"]);
            if(AccountService.IsAdmin && owner!=AccountService.CurrentUserId)NotificationsService.Add(owner,"Ticket updated","Ticket #"+id+" has a new response or status.");
            else if(!AccountService.IsAdmin)NotificationsService.Admins("Ticket reply","Ticket #"+id+" has a new reply.");
            txtReply.Text="";Show(id);Bind();Input.Message(lblReply,"Ticket updated.",false);
        }
        catch(ArgumentException ex){Input.Message(lblReply,ex.Message,true);}
    }
}
