
using System;
using System.Data;

public partial class UserDashboard : UserPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Display logged-in user's name
            litName.Text = Server.HtmlEncode(Convert.ToString(Session["FullName"]));

            // Existing database query - preserved
            DataTable dt = Db.GetTable(@"SELECT COUNT(*) Total,
                SUM(CASE WHEN Status='Pending' THEN 1 ELSE 0 END) Pending,
                SUM(CASE WHEN Status='Approved' THEN 1 ELSE 0 END) Approved
                FROM Appointments WHERE UserID=" + CurrentUserId);

            // Total appointment requests
            litTotal.Text = Convert.ToString(dt.Rows[0]["Total"]);

            // Pending requests
            litPending.Text = dt.Rows[0]["Pending"] == DBNull.Value
                ? "0"
                : Convert.ToString(dt.Rows[0]["Pending"]);

            // Approved requests
            litApproved.Text = dt.Rows[0]["Approved"] == DBNull.Value
                ? "0"
                : Convert.ToString(dt.Rows[0]["Approved"]);
        }
    }
}
