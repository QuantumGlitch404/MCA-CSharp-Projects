using System;
using System.Data;

public partial class AdminDashboard : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dt = Db.GetTable(@"SELECT COUNT(*) Total,
            SUM(CASE WHEN Status='Pending' THEN 1 ELSE 0 END) Pending,
            SUM(CASE WHEN Status='Approved' THEN 1 ELSE 0 END) Approved,
            SUM(CASE WHEN Status='Rejected' THEN 1 ELSE 0 END) Rejected FROM Appointments");
            litTotal.Text = Convert.ToString(dt.Rows[0]["Total"]);
            litPending.Text = Val(dt.Rows[0]["Pending"]); litApproved.Text = Val(dt.Rows[0]["Approved"]); litRejected.Text = Val(dt.Rows[0]["Rejected"]);
        }
    }
    private string Val(object value) { return value == DBNull.Value ? "0" : Convert.ToString(value); }
}
