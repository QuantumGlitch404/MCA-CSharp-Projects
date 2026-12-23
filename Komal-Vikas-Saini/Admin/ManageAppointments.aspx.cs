using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class ManageAppointments : AdminPage
{
    protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
    protected void btnFilter_Click(object sender, EventArgs e) { BindGrid(); }
    private void BindGrid()
    {
        string sql = @"SELECT a.AppointmentID,u.FullName,c.CategoryName,s.SlotDate,
        CONVERT(varchar(5),s.StartTime,108)+' - '+CONVERT(varchar(5),s.EndTime,108) TimeRange,
        a.Description,a.Status FROM Appointments a JOIN Users u ON a.UserID=u.UserID
        JOIN ServiceCategories c ON a.CategoryID=c.CategoryID JOIN AppointmentSlots s ON a.SlotID=s.SlotID
        WHERE (@Status='' OR a.Status=@Status) AND (@Date IS NULL OR s.SlotDate=@Date)
        ORDER BY s.SlotDate DESC,s.StartTime";
        DateTime date;
        object dateValue = DateTime.TryParse(txtDate.Text, out date) ? (object)date.Date : DBNull.Value;
        gvRequests.DataSource = Db.GetTable(sql, new SqlParameter("@Status", ddlStatus.SelectedValue),
            new SqlParameter("@Date", dateValue));
        gvRequests.DataBind();
    }
    protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ApproveRequest" || e.CommandName == "RejectRequest")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvRequests.DataKeys[index].Value);
            string status = e.CommandName == "ApproveRequest" ? "Approved" : "Rejected";
            int count = Db.Execute("UPDATE Appointments SET Status=@S WHERE AppointmentID=@A AND Status='Pending'",
                new SqlParameter("@S", status), new SqlParameter("@A", id));
            lblMessage.Text = count > 0 ? "Request " + status.ToLower() + "." : "Only pending requests can be updated.";
            lblMessage.CssClass = count > 0 ? "message success" : "message";
            BindGrid();
        }
    }
}
