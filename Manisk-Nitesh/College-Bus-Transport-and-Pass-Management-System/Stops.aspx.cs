using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
public partial class Stops : SecurePage
{
    protected void Page_Load(object sender,EventArgs e){if(!IsPostBack){BindRoutes();BindGrid();}}
    private void BindRoutes()
    {
        ddlRoute.DataSource=Db.Table("SELECT RouteId,RouteName FROM dbo.Routes ORDER BY RouteName");
        ddlRoute.DataTextField="RouteName";ddlRoute.DataValueField="RouteId";ddlRoute.DataBind();
        ddlRoute.Items.Insert(0,new ListItem("Select route","0"));
    }
    private void BindGrid()
    {
        gvStops.DataSource=Db.Table(@"SELECT s.StopId,r.RouteName,s.StopName,s.StopOrder,
          CONVERT(varchar(5),s.PickupTime,108) Pickup,CASE WHEN s.IsActive=1 THEN 'Active' ELSE 'Inactive' END Status
          FROM dbo.Stops s JOIN dbo.Routes r ON r.RouteId=s.RouteId
          WHERE @search='' OR s.StopName LIKE @like ORDER BY r.RouteName,s.StopOrder",
          Db.P("@search",txtSearch.Text.Trim()),Db.P("@like","%"+txtSearch.Text.Trim()+"%"));gvStops.DataBind();
    }
    protected void btnSearch_Click(object sender,EventArgs e){BindGrid();}
    private void Clear(){hidId.Value="";ddlRoute.SelectedIndex=0;txtName.Text="";txtOrder.Text="";txtTime.Text="";ddlActive.SelectedValue="1";}
    protected void btnClear_Click(object sender,EventArgs e){Clear();}
    protected void btnSave_Click(object sender,EventArgs e) { Save(false); }
    protected void btnUpdate_Click(object sender,EventArgs e) { Save(true); }
    private void Save(bool editing)
    {
        try
        {
            int route=Input.SelectId(ddlRoute,"route");string name=Input.Required(txtName.Text,"Stop name",100);
            int order=Input.PositiveInt(txtOrder.Text,"Stop order",100);TimeSpan pickup=Input.Time(txtTime.Text,"Pickup time");
            int id;
            if (!Int32.TryParse(hidId.Value,out id) || id <= 0) id = 0;
            if (editing && id == 0) throw new ArgumentException("Select a stop using Edit before clicking Update.");
            if(editing)
            {
                var old=Db.Table("SELECT RouteId FROM dbo.Stops WHERE StopId=@id",Db.P("@id",id));
                if(old.Rows.Count==0)throw new ArgumentException("Stop no longer exists.");
                if(Convert.ToInt32(old.Rows[0]["RouteId"])!=route)
                {
                    int used=Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.TransportRequests WHERE StopId=@id",Db.P("@id",id)));
                    if(used>0)throw new ArgumentException("Cannot move a stop to another route while transport requests reference it.");
                }
                int changed=Db.Run(@"UPDATE dbo.Stops SET RouteId=@route,StopName=@name,StopOrder=@ord,PickupTime=@time,IsActive=@active WHERE StopId=@id",
                 Db.P("@route",route),Db.P("@name",name),Db.P("@ord",order),Db.P("@time",pickup),Db.P("@active",ddlActive.SelectedValue=="1"),Db.P("@id",id));
                if (changed != 1) throw new ArgumentException("Stop not found. Reload and try again.");
            }
            else Db.Run(@"INSERT INTO dbo.Stops(RouteId,StopName,StopOrder,PickupTime,IsActive) VALUES(@route,@name,@ord,@time,@active)",
             Db.P("@route",route),Db.P("@name",name),Db.P("@ord",order),Db.P("@time",pickup),Db.P("@active",ddlActive.SelectedValue=="1"));
            Clear();BindGrid();Input.Message(lblMessage,editing ? "Stop updated." : "Stop added.",false);
        }
        catch(SqlException){Input.Message(lblMessage,"Could not save stop. Stop order and names must be unique within each route.",true);}
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
    }
    protected void gvStops_SelectedIndexChanged(object sender,EventArgs e)
    {
        int id=Convert.ToInt32(gvStops.SelectedDataKey.Value);var t=Db.Table("SELECT * FROM dbo.Stops WHERE StopId=@id",Db.P("@id",id));if(t.Rows.Count==0)return;
        DataRow r=t.Rows[0];hidId.Value=id.ToString();ddlRoute.SelectedValue=r["RouteId"].ToString();
        txtName.Text=r["StopName"].ToString();txtOrder.Text=r["StopOrder"].ToString();
        txtTime.Text=((TimeSpan)r["PickupTime"]).ToString(@"hh\:mm");ddlActive.SelectedValue=Convert.ToBoolean(r["IsActive"])?"1":"0";
    }
    protected void gvStops_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "DeleteRecord") return;
        int id;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0)
        { Input.Message(lblMessage, "Invalid stop selection.", true); return; }
        try
        {
            int changed = Db.Run(@"DELETE FROM dbo.Stops WHERE StopId=@id
                AND NOT EXISTS (SELECT 1 FROM dbo.TransportRequests WHERE StopId=@id)", Db.P("@id", id));
            Clear(); gvStops.SelectedIndex = -1; BindGrid();
            Input.Message(lblMessage, changed == 1 ? "Stop deleted." :
                "Cannot delete a stop used by a transport request. Delete dependent requests first, or set it inactive.", changed != 1);
        }
        catch (SqlException) { Input.Message(lblMessage, "Stop could not be deleted because related records exist.", true); }
    }

}
