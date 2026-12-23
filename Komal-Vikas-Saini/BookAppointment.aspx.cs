
using System;
using System.Data;
using System.Data.SqlClient;

public partial class BookAppointment : UserPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) { LoadCategories(); LoadSlots(); }
    }

    private void LoadCategories()
    {
        ddlCategory.DataSource = Db.GetTable("SELECT CategoryID,CategoryName FROM ServiceCategories WHERE IsActive=1 ORDER BY CategoryName");
        ddlCategory.DataTextField = "CategoryName";
        ddlCategory.DataValueField = "CategoryID";
        ddlCategory.DataBind();

        ddlCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select service --", ""));
    }

    private void LoadSlots()
    {
        DataTable dt = Db.GetTable(@"SELECT s.SlotID, CONVERT(varchar(10),s.SlotDate,103)+' | '+CONVERT(varchar(5),s.StartTime,108)+' - '+CONVERT(varchar(5),s.EndTime,108) SlotText
            FROM AppointmentSlots s WHERE s.SlotDate>=CAST(GETDATE() AS date)
            AND NOT EXISTS(SELECT 1 FROM Appointments a WHERE a.SlotID=s.SlotID AND a.Status IN ('Pending','Approved'))
            ORDER BY s.SlotDate,s.StartTime");

        ddlSlot.DataSource = dt;
        ddlSlot.DataTextField = "SlotText";
        ddlSlot.DataValueField = "SlotID";
        ddlSlot.DataBind();

        ddlSlot.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select slot --", ""));
    }

    protected void btnBook_Click(object sender, EventArgs e)
    {
        int category, slot;

        if (!int.TryParse(ddlCategory.SelectedValue, out category) ||
            !int.TryParse(ddlSlot.SelectedValue, out slot) ||
            txtDescription.Text.Trim() == "")
        {
            lblMessage.Text = "Select a service, a slot and enter a description.";
            return;
        }

        try
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                using (SqlTransaction tr = con.BeginTransaction())
                {
                    SqlCommand check = new SqlCommand(@"SELECT COUNT(*) FROM AppointmentSlots s WHERE s.SlotID=@S AND s.SlotDate>=CAST(GETDATE() AS date)
                    AND NOT EXISTS(SELECT 1 FROM Appointments a WHERE a.SlotID=s.SlotID AND a.Status IN ('Pending','Approved'))", con, tr);

                    check.Parameters.AddWithValue("@S", slot);

                    if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                    {
                        tr.Rollback();
                        lblMessage.Text = "This slot is no longer available. Refresh and choose another.";
                        LoadSlots();
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(@"INSERT INTO Appointments(UserID,CategoryID,SlotID,Description,Status,RequestDate)
                    VALUES(@U,@C,@S,@D,'Pending',GETDATE())", con, tr);

                    cmd.Parameters.AddWithValue("@U", CurrentUserId);
                    cmd.Parameters.AddWithValue("@C", category);
                    cmd.Parameters.AddWithValue("@S", slot);
                    cmd.Parameters.AddWithValue("@D", txtDescription.Text.Trim());

                    cmd.ExecuteNonQuery();
                    tr.Commit();
                }
            }

            lblMessage.CssClass = "message success";
            lblMessage.Text = "Request submitted. Current status: Pending.";
            LoadSlots();
        }
        catch
        {
            lblMessage.Text = "Unable to submit request. Please try again.";
        }
    }
}
