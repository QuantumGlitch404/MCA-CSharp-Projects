using System;
using System.Web.Security;
using System.Web.UI;
public partial class Login : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && User.Identity.IsAuthenticated) Response.Redirect("~/Dashboard.aspx");
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            if (Authentication.CheckCredentials(txtUsername.Text, txtPassword.Text))
                AccountService.BeginSignIn(AccountService.ByUsername(txtUsername.Text.Trim()));
            else Input.Message(lblMessage, "Incorrect username or password.", true);
        }
        catch (Exception)
        {
            Input.Message(lblMessage, "Sign-in failed. Check the configured database connection.", true);
        }
    }
}
