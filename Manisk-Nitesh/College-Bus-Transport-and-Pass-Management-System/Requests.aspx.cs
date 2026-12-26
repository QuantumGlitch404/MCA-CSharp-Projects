using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Requests : SecurePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        BindStudents();
        BindRoutes();
        BindStops();
        BindGrid();
    }

    private void BindStudents()
    {
        ddlStudent.DataSource = Db.Table(@"
            SELECT StudentId, EnrollmentNo + ' - ' + FullName AS DisplayName
            FROM dbo.Students WHERE IsActive=1 ORDER BY FullName");
        ddlStudent.DataValueField = "StudentId";
        ddlStudent.DataTextField = "DisplayName";
        ddlStudent.DataBind();
        ddlStudent.Items.Insert(0, new ListItem("Select Student", "0"));
    }

    private void BindRoutes()
    {
        ddlRoute.DataSource = Db.Table(@"
            SELECT r.RouteId, r.RouteName FROM dbo.Routes r
            JOIN dbo.Buses b ON b.BusId=r.BusId
            WHERE r.IsActive=1 AND b.IsActive=1 ORDER BY r.RouteName");
        ddlRoute.DataValueField = "RouteId";
        ddlRoute.DataTextField = "RouteName";
        ddlRoute.DataBind();
        ddlRoute.Items.Insert(0, new ListItem("Select Route", "0"));
    }

    private void BindStops()
    {
        int route;
        if (!Int32.TryParse(ddlRoute.SelectedValue, out route)) route = 0;
        ddlStop.DataSource = Db.Table(@"
            SELECT StopId, StopName FROM dbo.Stops WHERE RouteId=@route AND IsActive=1
            ORDER BY StopOrder", Db.P("@route", route));
        ddlStop.DataValueField = "StopId";
        ddlStop.DataTextField = "StopName";
        ddlStop.DataBind();
        ddlStop.Items.Insert(0, new ListItem("Select Stop", "0"));
    }

    protected void ddlRoute_SelectedIndexChanged(object sender, EventArgs e) { BindStops(); }
    protected void btnSearch_Click(object sender, EventArgs e) { BindGrid(); }
    protected void btnClear_Click(object sender, EventArgs e) { Clear(); }

    private void Clear()
    {
        hidId.Value = "";
        if (ddlStudent.Items.Count > 0) ddlStudent.SelectedIndex = 0;
        if (ddlRoute.Items.Count > 0) ddlRoute.SelectedIndex = 0;
        BindStops();
        txtNotes.Text = "";
    }

    private void BindGrid()
    {
        string search = txtSearch.Text.Trim();
        gvRequests.DataSource = Db.Table(@"
            SELECT tr.RequestId,s.EnrollmentNo,s.FullName,r.RouteName,st.StopName,
                   tr.Status,tr.RequestDate
            FROM dbo.TransportRequests tr
            JOIN dbo.Students s ON tr.StudentId=s.StudentId
            JOIN dbo.Routes r ON tr.RouteId=r.RouteId
            JOIN dbo.Stops st ON tr.StopId=st.StopId
            WHERE @search='' OR s.EnrollmentNo LIKE @like
               OR s.FullName LIKE @like OR r.RouteName LIKE @like
            ORDER BY CASE WHEN tr.Status='Pending' THEN 0 ELSE 1 END,
                     tr.RequestDate DESC,tr.RequestId DESC",
            Db.P("@search", search), Db.P("@like", "%"+search+"%"));
        gvRequests.DataBind();
    }

    protected void btnRequest_Click(object sender, EventArgs e) { Save(false); }
    protected void btnUpdate_Click(object sender, EventArgs e) { Save(true); }

    private void Save(bool updating)
    {
        try
        {
            int id;
            if (!Int32.TryParse(hidId.Value, out id) || id <= 0) id = 0;
            if (updating && id == 0)
                throw new ArgumentException("Select a pending request using Edit before clicking Update.");

            int student = Input.SelectId(ddlStudent, "student");
            int route = Input.SelectId(ddlRoute, "route");
            int stop = Input.SelectId(ddlStop, "pickup stop");
            string notes = (txtNotes.Text ?? "").Trim();
            if (notes.Length > 200) throw new ArgumentException("Notes may contain at most 200 characters.");

            int eligible = Convert.ToInt32(Db.Scalar(@"
                SELECT COUNT(*) FROM dbo.Stops st
                JOIN dbo.Routes r ON r.RouteId=st.RouteId
                JOIN dbo.Buses b ON b.BusId=r.BusId
                JOIN dbo.Students s ON s.StudentId=@student
                WHERE st.StopId=@stop AND st.RouteId=@route
                  AND st.IsActive=1 AND r.IsActive=1 AND b.IsActive=1 AND s.IsActive=1",
                Db.P("@student", student),Db.P("@stop",stop),Db.P("@route",route)));
            if (eligible != 1)
                throw new ArgumentException("Choose an active student, bus route and pickup stop.");

            int existing = Convert.ToInt32(Db.Scalar(@"
                SELECT COUNT(*) FROM dbo.TransportRequests tr
                WHERE tr.StudentId=@student AND tr.RequestId<>@id AND
                    (tr.Status='Pending' OR
                      (tr.Status='Approved' AND
                       (NOT EXISTS(SELECT 1 FROM dbo.BusPasses bp WHERE bp.RequestId=tr.RequestId)
                        OR EXISTS(SELECT 1 FROM dbo.BusPasses bp WHERE bp.RequestId=tr.RequestId
                            AND bp.ValidTo>=CAST(GETDATE() AS date)))))",
                Db.P("@student",student),Db.P("@id",id)));
            if (existing > 0) throw new ArgumentException("Student already has an open request or active pass.");

            if (updating)
            {
                int changed = Db.Run(@"
                    UPDATE dbo.TransportRequests SET StudentId=@student,RouteId=@route,
                        StopId=@stop,Notes=@notes
                    WHERE RequestId=@id AND Status='Pending'
                      AND NOT EXISTS(SELECT 1 FROM dbo.BusPasses WHERE RequestId=@id)",
                    Db.P("@student",student),Db.P("@route",route),Db.P("@stop",stop),
                    Db.P("@notes",notes),Db.P("@id",id));
                if (changed != 1)
                    throw new ArgumentException("Only existing pending requests without passes can be edited.");
            }
            else
            {
                Db.Run(@"INSERT INTO dbo.TransportRequests(StudentId,RouteId,StopId,Status,Notes)
                    VALUES(@student,@route,@stop,'Pending',@notes)",
                    Db.P("@student",student),Db.P("@route",route),Db.P("@stop",stop),Db.P("@notes",notes));
            }
            Clear(); BindGrid();
            Input.Message(lblMessage, updating ? "Transport request updated." : "Transport request added.",false);
        }
        catch (ArgumentException ex) { Input.Message(lblMessage, ex.Message, true); }
        catch (SqlException) { Input.Message(lblMessage, "Request could not be saved. Check related records.", true); }
    }

    protected void gvRequests_SelectedIndexChanged(object sender, EventArgs e)
    {
        int id = Convert.ToInt32(gvRequests.SelectedDataKey.Value);
        var details = Db.Table(@"
            SELECT StudentId,RouteId,StopId,Notes,Status FROM dbo.TransportRequests WHERE RequestId=@id",
            Db.P("@id",id));
        if (details.Rows.Count == 0) { Input.Message(lblMessage,"Request not found.",true);return; }
        DataRow r = details.Rows[0];
        if (r["Status"].ToString() != "Pending")
        { Input.Message(lblMessage,"Only pending requests can be edited.",true); return; }
        if (ddlStudent.Items.FindByValue(r["StudentId"].ToString()) == null ||
            ddlRoute.Items.FindByValue(r["RouteId"].ToString()) == null)
        { Input.Message(lblMessage,"Student or route is inactive. Reactivate it before editing.",true); return; }
        ddlStudent.SelectedValue = r["StudentId"].ToString();
        ddlRoute.SelectedValue = r["RouteId"].ToString();
        BindStops();
        if (ddlStop.Items.FindByValue(r["StopId"].ToString()) == null)
        { Clear();Input.Message(lblMessage,"Pickup stop is inactive. Reactivate it before editing.",true);return; }
        ddlStop.SelectedValue = r["StopId"].ToString();
        txtNotes.Text = r["Notes"].ToString();
        hidId.Value = id.ToString();
        Input.Message(lblMessage,"Request loaded. Edit the fields and click Update Request.",false);
    }

    protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string commandName = e.CommandName;
        if (commandName != "ApproveRequest" && commandName != "RejectRequest"
            && commandName != "DeleteRequest") return;
        int id;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument),out id) || id <= 0)
        { Input.Message(lblMessage,"Invalid request selection.",true); return; }
        try
        {
            if (commandName == "DeleteRequest")
            {
                // The request may own passes. Delete both atomically after explicit confirmation.
                using (var connection = Db.Open())
                using (var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
                using (var sql = connection.CreateCommand())
                {
                    sql.Transaction = transaction;
                    sql.CommandText = @"DELETE FROM dbo.BusPasses WHERE RequestId=@id;
                        DELETE FROM dbo.TransportRequests WHERE RequestId=@id;
                        SELECT @@ROWCOUNT;";
                    sql.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    int removed = Convert.ToInt32(sql.ExecuteScalar());
                    if (removed != 1)
                    { transaction.Rollback(); Input.Message(lblMessage,"Request already removed.",true);BindGrid();return; }
                    transaction.Commit();
                }
                Clear(); gvRequests.SelectedIndex=-1; BindGrid();
                Input.Message(lblMessage,"Request and its bus passes deleted.",false);
                return;
            }
            int changed;
            if (commandName == "ApproveRequest")
            {
                changed = Db.Run(@"
                    UPDATE tr SET Status='Approved' FROM dbo.TransportRequests tr
                    JOIN dbo.Students s ON s.StudentId=tr.StudentId
                    JOIN dbo.Routes r ON r.RouteId=tr.RouteId
                    JOIN dbo.Buses b ON b.BusId=r.BusId
                    JOIN dbo.Stops st ON st.StopId=tr.StopId
                    WHERE tr.RequestId=@id AND tr.Status='Pending'
                      AND s.IsActive=1 AND r.IsActive=1 AND b.IsActive=1 AND st.IsActive=1",
                    Db.P("@id",id));
            }
            else
            {
                changed=Db.Run(@"UPDATE dbo.TransportRequests SET Status='Rejected'
                    WHERE RequestId=@id AND Status='Pending'",Db.P("@id",id));
            }
            BindGrid();
            Input.Message(lblMessage, changed == 1 ? "Request status updated." :
                "Only pending requests with active related records can be approved or rejected.", changed != 1);
        }
        catch (SqlException) { Input.Message(lblMessage,"Database error. Request was not changed.",true); }
    }
}
