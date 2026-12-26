using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Routes : SecurePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        BindBuses(0);
        BindGrid();
    }

    private void BindBuses(int editedRouteId)
    {
        // Only unassigned active buses can be selected for a new route.
        // Keep the route's existing bus in the list even if it was deactivated.
        ddlBus.DataSource = Db.Table(@"
            SELECT b.BusId, b.BusNumber
            FROM dbo.Buses AS b
            LEFT JOIN dbo.Routes AS assigned ON assigned.BusId = b.BusId
            WHERE (b.IsActive = 1 AND assigned.RouteId IS NULL)
               OR assigned.RouteId = @editedRouteId
            ORDER BY b.BusNumber", Db.P("@editedRouteId", editedRouteId));
        ddlBus.DataTextField = "BusNumber";
        ddlBus.DataValueField = "BusId";
        ddlBus.DataBind();
        ddlBus.Items.Insert(0, new ListItem("Select Bus", "0"));
    }

    private void BindGrid()
    {
        string search = txtSearch.Text.Trim();
        gvRoutes.DataSource = Db.Table(@"
            SELECT r.RouteId, r.RouteName, r.StartPoint, r.EndPoint,
                   b.BusNumber, CONVERT(varchar(5), r.DepartureTime, 108) AS Departure,
                   CASE WHEN r.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
            FROM dbo.Routes AS r
            INNER JOIN dbo.Buses AS b ON b.BusId = r.BusId
            WHERE @search = '' OR r.RouteName LIKE @like
              OR r.StartPoint LIKE @like OR r.EndPoint LIKE @like
            ORDER BY r.RouteName",
            Db.P("@search", search), Db.P("@like", "%" + search + "%"));
        gvRoutes.DataBind();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Clear();
    }

    private void Clear()
    {
        hidId.Value = "";
        txtName.Text = "";
        txtStart.Text = "";
        txtEnd.Text = "";
        txtTime.Text = "";
        ddlActive.SelectedValue = "1";
        BindBuses(0);
    }

    protected void btnSave_Click(object sender, EventArgs e) { Save(false); }
    protected void btnUpdate_Click(object sender, EventArgs e) { Save(true); }
    private void Save(bool editing)
    {
        try
        {
            string name = Input.Required(txtName.Text, "Route name", 100);
            string start = Input.Required(txtStart.Text, "Start point", 100);
            string end = Input.Required(txtEnd.Text, "End point", 100);
            int busId = Input.SelectId(ddlBus, "bus");
            TimeSpan departure = Input.Time(txtTime.Text, "Departure time");
            bool isActive = ddlActive.SelectedValue == "1";

            if (String.Equals(start, end, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Start and end points must be different.");

            int routeId;
            if (!Int32.TryParse(hidId.Value, out routeId) || routeId <= 0) routeId = 0;
            if (editing && routeId == 0) throw new ArgumentException("Select a route using Edit before clicking Update.");
            if (editing)
            {
                DataTable previous = Db.Table(
                    "SELECT BusId FROM dbo.Routes WHERE RouteId = @id",
                    Db.P("@id", routeId));
                if (previous.Rows.Count == 0)
                    throw new ArgumentException("Route no longer exists.");

                if (Convert.ToInt32(previous.Rows[0]["BusId"]) != busId)
                {
                    int livePasses = Convert.ToInt32(Db.Scalar(@"
                        SELECT COUNT(*) FROM dbo.TransportRequests AS tr
                        INNER JOIN dbo.BusPasses AS bp ON bp.RequestId = tr.RequestId
                        WHERE tr.RouteId = @id AND bp.ValidTo >= CAST(GETDATE() AS date)",
                        Db.P("@id", routeId)));
                    if (livePasses > 0)
                        throw new ArgumentException(
                            "Cannot change buses while valid or future passes exist for this route.");
                }

                int changed = Db.Run(@"
                    UPDATE dbo.Routes
                       SET RouteName = @name, StartPoint = @start, EndPoint = @end,
                           BusId = @bus, DepartureTime = @departure, IsActive = @active
                     WHERE RouteId = @id",
                    Db.P("@name", name), Db.P("@start", start), Db.P("@end", end),
                    Db.P("@bus", busId), Db.P("@departure", departure),
                    Db.P("@active", isActive), Db.P("@id", routeId));
                if (changed != 1) throw new ArgumentException("Route not found. Reload and try again.");
            }
            else
            {
                Db.Run(@"
                    INSERT INTO dbo.Routes
                        (RouteName, StartPoint, EndPoint, BusId, DepartureTime, IsActive)
                    VALUES (@name, @start, @end, @bus, @departure, @active)",
                    Db.P("@name", name), Db.P("@start", start), Db.P("@end", end),
                    Db.P("@bus", busId), Db.P("@departure", departure),
                    Db.P("@active", isActive));
            }

            Clear();
            BindGrid();
            Input.Message(lblMessage, editing ? "Route updated." : "Route added.", false);
        }
        catch (SqlException)
        {
            Input.Message(lblMessage,
                "Could not save the route. Route names and bus assignments must be unique.", true);
        }
        catch (ArgumentException ex)
        {
            Input.Message(lblMessage, ex.Message, true);
        }
    }

    protected void gvRoutes_SelectedIndexChanged(object sender, EventArgs e)
    {
        int id = Convert.ToInt32(gvRoutes.SelectedDataKey.Value);
        DataTable details = Db.Table(
            "SELECT * FROM dbo.Routes WHERE RouteId = @id", Db.P("@id", id));
        if (details.Rows.Count == 0) return;

        DataRow route = details.Rows[0];
        hidId.Value = id.ToString();
        txtName.Text = route["RouteName"].ToString();
        txtStart.Text = route["StartPoint"].ToString();
        txtEnd.Text = route["EndPoint"].ToString();
        txtTime.Text = ((TimeSpan)route["DepartureTime"]).ToString(@"hh\:mm");
        ddlActive.SelectedValue = Convert.ToBoolean(route["IsActive"]) ? "1" : "0";

        BindBuses(id);
        ddlBus.SelectedValue = route["BusId"].ToString();
    }
    protected void gvRoutes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "DeleteRecord") return;
        int id;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0)
        { Input.Message(lblMessage, "Invalid route selection.", true); return; }
        try
        {
            int changed = Db.Run(@"DELETE FROM dbo.Routes WHERE RouteId=@id
                AND NOT EXISTS (SELECT 1 FROM dbo.Stops WHERE RouteId=@id)
                AND NOT EXISTS (SELECT 1 FROM dbo.TransportRequests WHERE RouteId=@id)", Db.P("@id", id));
            Clear(); gvRoutes.SelectedIndex = -1; BindGrid();
            Input.Message(lblMessage, changed == 1 ? "Route deleted." :
                "Cannot delete a route with stops or transport requests. Remove dependent records first, or set it inactive.", changed != 1);
        }
        catch (SqlException) { Input.Message(lblMessage, "Route could not be deleted because related records exist.", true); }
    }

}
