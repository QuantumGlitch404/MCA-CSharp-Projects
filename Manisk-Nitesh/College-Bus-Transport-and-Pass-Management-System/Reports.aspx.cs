using System;
using System.Web.UI.WebControls;

public partial class Reports : SecurePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        BindRoutes();
        BindReports();
    }

    private void BindRoutes()
    {
        ddlRoute.DataSource = Db.Table(
            "SELECT RouteId, RouteName FROM dbo.Routes ORDER BY RouteName");
        ddlRoute.DataTextField = "RouteName";
        ddlRoute.DataValueField = "RouteId";
        ddlRoute.DataBind();
        ddlRoute.Items.Insert(0, new ListItem("All Routes", "0"));
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        BindReports();
    }

    private void BindReports()
    {
        int routeId;
        if (!Int32.TryParse(ddlRoute.SelectedValue, out routeId) || routeId < 0)
            routeId = 0;

        // The same filter is applied to all reports, not just the student list.
        // An occupied seat means a distinct student with a pass valid today.
        gvOccupancy.DataSource = Db.Table(@"
            SELECT r.RouteName, b.BusNumber, b.Capacity,
                   COUNT(DISTINCT tr.StudentId) AS Occupied,
                   b.Capacity - COUNT(DISTINCT tr.StudentId) AS Available
            FROM dbo.Routes AS r
            INNER JOIN dbo.Buses AS b ON b.BusId = r.BusId
            LEFT JOIN dbo.TransportRequests AS tr
                   ON tr.RouteId = r.RouteId
                  AND tr.Status = 'Approved'
                  AND EXISTS
                      (SELECT 1 FROM dbo.BusPasses AS bp
                       WHERE bp.RequestId = tr.RequestId
                         AND bp.ValidFrom <= CAST(GETDATE() AS date)
                         AND bp.ValidTo >= CAST(GETDATE() AS date))
            WHERE (@route = 0 OR r.RouteId = @route)
            GROUP BY r.RouteId, r.RouteName, b.BusNumber, b.Capacity
            ORDER BY r.RouteName", Db.P("@route", routeId));
        gvOccupancy.DataBind();

        gvStudents.DataSource = Db.Table(@"
            SELECT DISTINCT r.RouteName, s.EnrollmentNo, s.FullName,
                   st.StopName, bp.PassNumber, bp.ValidTo
            FROM dbo.BusPasses AS bp
            INNER JOIN dbo.TransportRequests AS tr ON tr.RequestId = bp.RequestId
            INNER JOIN dbo.Students AS s ON s.StudentId = tr.StudentId
            INNER JOIN dbo.Routes AS r ON r.RouteId = tr.RouteId
            INNER JOIN dbo.Stops AS st ON st.StopId = tr.StopId
            WHERE tr.Status = 'Approved'
              AND bp.ValidFrom <= CAST(GETDATE() AS date)
              AND bp.ValidTo >= CAST(GETDATE() AS date)
              AND (@route = 0 OR r.RouteId = @route)
            ORDER BY r.RouteName, s.FullName", Db.P("@route", routeId));
        gvStudents.DataBind();

        gvPayments.DataSource = Db.Table(@"
            SELECT bp.PassNumber, s.FullName, r.RouteName,
                   bp.Amount, bp.PaymentStatus,
                   CASE
                       WHEN bp.ValidTo < CAST(GETDATE() AS date) THEN 'Expired'
                       WHEN bp.ValidFrom > CAST(GETDATE() AS date) THEN 'Upcoming'
                       ELSE 'Valid'
                   END AS PassStatus
            FROM dbo.BusPasses AS bp
            INNER JOIN dbo.TransportRequests AS tr ON tr.RequestId = bp.RequestId
            INNER JOIN dbo.Students AS s ON s.StudentId = tr.StudentId
            INNER JOIN dbo.Routes AS r ON r.RouteId = tr.RouteId
            WHERE (@route = 0 OR r.RouteId = @route)
            ORDER BY bp.IssuedOn DESC", Db.P("@route", routeId));
        gvPayments.DataBind();
    }
}
