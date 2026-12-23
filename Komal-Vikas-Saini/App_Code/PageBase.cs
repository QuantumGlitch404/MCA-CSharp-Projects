using System;
using System.Web.UI;

public class UserPage : Page
{
    protected int CurrentUserId
    {
        get { return Convert.ToInt32(Session["UserID"]); }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (Session["UserID"] == null) Response.Redirect("~/Login.aspx");
    }
}

public class AdminPage : UserPage
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (Session["UserID"] != null && Convert.ToString(Session["Role"]) != "Admin")
            Response.Redirect("~/UserDashboard.aspx");
    }
}
