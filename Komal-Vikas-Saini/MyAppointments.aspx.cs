
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class MyAppointments : UserPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAppointments();
        }
    }

    private void BindAppointments()
    {
        DataTable dt = Db.GetTable(@"SELECT a.AppointmentID,c.CategoryName,s.SlotDate,
            CONVERT(varchar(5),s.StartTime,108) StartTime,a.Description,a.Status
            FROM Appointments a JOIN ServiceCategories c ON a.CategoryID=c.CategoryID
            JOIN AppointmentSlots s ON a.SlotID=s.SlotID WHERE a.UserID=@U ORDER BY a.RequestDate DESC",
            new SqlParameter("@U", CurrentUserId));

        // Summary statistics
        litTotal.Text = dt.Rows.Count.ToString();
        litPending.Text = CountStatus(dt, "Pending").ToString();
        litApproved.Text = CountStatus(dt, "Approved").ToString();
        litCancelled.Text = CountStatus(dt, "Cancelled").ToString();

        // Show timeline only when appointments exist
        pnlTimeline.Visible = dt.Rows.Count > 0;
        pnlEmpty.Visible = dt.Rows.Count == 0;

        // Bind appointment timeline
        rptAppointments.DataSource = dt;
        rptAppointments.DataBind();
    }

    private int CountStatus(DataTable dt, string status)
    {
        int count = 0;

        foreach (DataRow row in dt.Rows)
        {
            if (string.Equals(
                Convert.ToString(row["Status"]),
                status,
                StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }

        return count;
    }

    // CSS class according to appointment status
    protected string GetStatusCss(object status)
    {
        string value = Convert.ToString(status).Trim().ToLower();

        switch (value)
        {
            case "pending":
                return "pending status-pending";

            case "approved":
                return "approved status-approved";

            case "cancelled":
                return "cancelled status-cancelled";

            case "completed":
                return "completed status-completed";

            case "rejected":
                return "cancelled status-rejected";

            default:
                return "status-default";
        }
    }

    // Only pending or approved appointments can be cancelled
    protected bool IsCancelable(object status)
    {
        string value = Convert.ToString(status).Trim();

        return value.Equals("Pending", StringComparison.OrdinalIgnoreCase)
            || value.Equals("Approved", StringComparison.OrdinalIgnoreCase);
    }

    protected void rptAppointments_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "CancelRequest")
        {
            int id;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id))
            {
                lblMessage.Text = "Invalid appointment.";
                lblMessage.CssClass = "message";
                return;
            }

            int changed = Db.Execute(
                "UPDATE Appointments SET Status='Cancelled' WHERE AppointmentID=@A AND UserID=@U AND Status IN ('Pending','Approved')",
                new SqlParameter("@A", id),
                new SqlParameter("@U", CurrentUserId));

            lblMessage.Text = changed > 0
                ? "Appointment cancelled successfully."
                : "This appointment cannot be cancelled.";

            lblMessage.CssClass = changed > 0
                ? "message success"
                : "message";

            BindAppointments();
        }
    }
}