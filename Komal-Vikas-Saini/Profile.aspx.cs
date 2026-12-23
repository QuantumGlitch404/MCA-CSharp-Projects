
using System;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;

public partial class UserProfilePage : UserPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dt = Db.GetTable(
                "SELECT FullName, Email, Phone FROM Users WHERE UserID=@ID",
                new SqlParameter("@ID", CurrentUserId)
            );

            if (dt.Rows.Count > 0)
            {
                txtName.Text = Convert.ToString(dt.Rows[0]["FullName"]);
                txtEmail.Text = Convert.ToString(dt.Rows[0]["Email"]);
                txtPhone.Text = Convert.ToString(dt.Rows[0]["Phone"]);
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            lblMessage.Text = "Name is required.";
            return;
        }

        Db.Execute(
            "UPDATE Users SET FullName=@N, Phone=@P WHERE UserID=@ID",
            new SqlParameter("@N", txtName.Text.Trim()),
            new SqlParameter("@P", txtPhone.Text.Trim()),
            new SqlParameter("@ID", CurrentUserId)
        );

        Session["FullName"] = txtName.Text.Trim();

        lblMessage.CssClass = "message success";
        lblMessage.Text = "Profile updated successfully.";
    }
}
