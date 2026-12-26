using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
public partial class Buses : SecurePage
{
    protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
    private void BindGrid()
    {
        gvBuses.DataSource = Db.Table(@"SELECT BusId,BusNumber,Capacity,DriverName,ContactPhone,
          CASE WHEN IsActive=1 THEN 'Active' ELSE 'Inactive' END Status
          FROM dbo.Buses WHERE @search='' OR BusNumber LIKE @like OR DriverName LIKE @like ORDER BY BusNumber",
          Db.P("@search", txtSearch.Text.Trim()), Db.P("@like", "%"+txtSearch.Text.Trim()+"%"));
        gvBuses.DataBind();
    }
    protected void btnSearch_Click(object sender, EventArgs e) { BindGrid(); }
    protected void btnClear_Click(object sender, EventArgs e) { Clear(); }
    private void Clear()
    {
        hidId.Value=""; txtNumber.Text=""; txtCapacity.Text=""; txtDriver.Text=""; txtPhone.Text=""; ddlActive.SelectedValue="1";
    }
    protected void btnSave_Click(object sender, EventArgs e) { Save(false); }
    protected void btnUpdate_Click(object sender, EventArgs e) { Save(true); }
    private void Save(bool editing)
    {
        try
        {
            string number = Input.Required(txtNumber.Text,"Bus number",20);
            int capacity = Input.PositiveInt(txtCapacity.Text,"Capacity",100);
            string driver = Input.Required(txtDriver.Text,"Driver name",100);
            string phone = Input.Phone(txtPhone.Text,"Phone number");
            int id;
            if (!Int32.TryParse(hidId.Value, out id) || id <= 0) id = 0;
            if (editing && id == 0) throw new ArgumentException("Select a bus using Edit before clicking Update.");
            if (editing)
            {
                int currentPasses = Convert.ToInt32(Db.Scalar(@"SELECT COUNT(DISTINCT tr.StudentId) FROM dbo.TransportRequests tr
                 JOIN dbo.BusPasses bp ON bp.RequestId=tr.RequestId JOIN dbo.Routes r ON r.RouteId=tr.RouteId
                 WHERE r.BusId=@id AND bp.ValidFrom<=CAST(GETDATE() AS date) AND bp.ValidTo>=CAST(GETDATE() AS date)",Db.P("@id",id)));
                if (capacity < currentPasses) throw new ArgumentException("Capacity cannot be lower than the number of current pass holders.");
                int changed = Db.Run(@"UPDATE dbo.Buses SET BusNumber=@number,Capacity=@capacity,DriverName=@driver,
                  ContactPhone=@phone,IsActive=@active WHERE BusId=@id",Db.P("@number",number),Db.P("@capacity",capacity),Db.P("@driver",driver),Db.P("@phone",phone),Db.P("@active",ddlActive.SelectedValue=="1"),Db.P("@id",id));
                if (changed != 1) throw new ArgumentException("Bus not found. Reload and try again.");
            }
            else Db.Run(@"INSERT INTO dbo.Buses(BusNumber,Capacity,DriverName,ContactPhone,IsActive)
                 VALUES(@number,@capacity,@driver,@phone,@active)",Db.P("@number",number),Db.P("@capacity",capacity),Db.P("@driver",driver),Db.P("@phone",phone),Db.P("@active",ddlActive.SelectedValue=="1"));
            Clear();BindGrid(); Input.Message(lblMessage,editing ? "Bus updated." : "Bus added.",false);
        }
        catch (SqlException) { Input.Message(lblMessage,"Could not save bus. Check for duplicate bus numbers or a database problem.",true); }
        catch (ArgumentException ex) { Input.Message(lblMessage,ex.Message,true); }
    }
    protected void gvBuses_SelectedIndexChanged(object sender, EventArgs e)
    {
        int id=Convert.ToInt32(gvBuses.SelectedDataKey.Value);
        var t=Db.Table("SELECT * FROM dbo.Buses WHERE BusId=@id",Db.P("@id",id));
        if(t.Rows.Count==0)return;
        var row=t.Rows[0];hidId.Value=id.ToString();txtNumber.Text=row["BusNumber"].ToString();
        txtCapacity.Text=row["Capacity"].ToString();txtDriver.Text=row["DriverName"].ToString();
        txtPhone.Text=row["ContactPhone"].ToString();ddlActive.SelectedValue=Convert.ToBoolean(row["IsActive"])?"1":"0";
    }
    protected void gvBuses_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "DeleteRecord") return;
        int id;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0)
        { Input.Message(lblMessage, "Invalid bus selection.", true); return; }
        try
        {
            int changed = Db.Run(@"DELETE FROM dbo.Buses WHERE BusId=@id
                AND NOT EXISTS (SELECT 1 FROM dbo.Routes WHERE BusId=@id)", Db.P("@id", id));
            Clear(); gvBuses.SelectedIndex = -1; BindGrid();
            Input.Message(lblMessage, changed == 1 ? "Bus deleted." :
                "Cannot delete this bus while it is assigned to a route. Delete dependent routes first, or set the bus inactive.", changed != 1);
        }
        catch (SqlException) { Input.Message(lblMessage, "Bus could not be deleted because related records exist.", true); }
    }

}
