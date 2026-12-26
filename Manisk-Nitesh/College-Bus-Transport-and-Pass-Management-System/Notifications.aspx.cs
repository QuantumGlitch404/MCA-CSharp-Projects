using System;
using System.Web.UI.WebControls;
public partial class NotificationsPage:PortalPage
{
    protected void Page_Load(object sender,EventArgs e){if(!IsPostBack)Bind();}
    private void Bind()
    {
        gvMessages.DataSource=Db.Table("SELECT TOP (100) NotificationId,Title,Body,IsRead,CreatedAt FROM dbo.Notifications WHERE UserId=@id ORDER BY CreatedAt DESC",Db.P("@id",AccountService.CurrentUserId));gvMessages.DataBind();
    }
    protected void btnReadAll_Click(object sender,EventArgs e)
    {Db.Run("UPDATE dbo.Notifications SET IsRead=1 WHERE UserId=@id",Db.P("@id",AccountService.CurrentUserId));Bind();}
    protected void gvMessages_RowCommand(object sender,GridViewCommandEventArgs e)
    {
        if(e.CommandName!="ReadOne")return;
        int id;if(!Int32.TryParse(Convert.ToString(e.CommandArgument),out id))return;
        Db.Run("UPDATE dbo.Notifications SET IsRead=1 WHERE NotificationId=@n AND UserId=@u",Db.P("@n",id),Db.P("@u",AccountService.CurrentUserId));Bind();
    }
}
