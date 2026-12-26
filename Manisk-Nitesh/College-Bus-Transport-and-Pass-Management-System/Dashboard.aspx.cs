using System;
public partial class Dashboard : SecurePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        litBuses.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM dbo.Buses"));
        litRoutes.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM dbo.Routes WHERE IsActive = 1"));
        litStudents.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM dbo.Students WHERE IsActive = 1"));
        litPasses.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM dbo.BusPasses WHERE ValidFrom <= CAST(GETDATE() AS date) AND ValidTo >= CAST(GETDATE() AS date)"));
        gvRecent.DataSource = Db.Table(@"SELECT TOP 6 s.FullName,r.RouteName,st.StopName,tr.Status,tr.RequestDate
          FROM dbo.TransportRequests tr JOIN dbo.Students s ON s.StudentId=tr.StudentId
          JOIN dbo.Routes r ON r.RouteId=tr.RouteId JOIN dbo.Stops st ON st.StopId=tr.StopId
          ORDER BY tr.RequestDate DESC");
        gvRecent.DataBind();
    }
}
