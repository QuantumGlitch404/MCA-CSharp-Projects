using System;
using System.Data.SqlClient;

public partial class ManageSlots : AdminPage
{
    protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
    private void BindGrid()
    {
        gvSlots.DataSource = Db.GetTable(@"SELECT SlotID,SlotDate,StartTime,EndTime FROM AppointmentSlots
            ORDER BY SlotDate DESC,StartTime");
        gvSlots.DataBind();
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        DateTime date; TimeSpan start, end;
        if (!DateTime.TryParse(txtDate.Text, out date) || !TimeSpan.TryParse(txtStart.Text, out start) ||
            !TimeSpan.TryParse(txtEnd.Text, out end) || date.Date < DateTime.Today || end <= start)
        { lblMessage.Text = "Enter a future date and valid start/end times."; return; }
        try
        {
            Db.Execute("INSERT INTO AppointmentSlots(SlotDate,StartTime,EndTime) VALUES(@D,@S,@E)",
                new SqlParameter("@D", date.Date), new SqlParameter("@S", start), new SqlParameter("@E", end));
            lblMessage.Text = "Slot added."; lblMessage.CssClass = "message success"; BindGrid();
        }
        catch { lblMessage.Text = "Could not add slot. Check that the slot does not already exist."; }
    }
}
