using System;
using System.Web.Security;
using System.Web.UI;
public partial class Logout : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Abandon();
        Response.Redirect("~/Login.aspx", true);
    }
}
