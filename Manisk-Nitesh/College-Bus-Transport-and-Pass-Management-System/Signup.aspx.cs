using System;
using System.Data.SqlClient;
using System.Web.UI;
public partial class Signup: Page
{
    protected void btnCreate_Click(object sender,EventArgs e)
    {
        try
        {
            int id=AccountService.Register(txtUser.Text,txtName.Text,txtEmail.Text,txtPassword.Text);
            NotificationsService.Admins("New member account","A new member account has registered.");
            AccountService.FinishSignIn(AccountService.ById(id));
        }
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
        catch(SqlException){Input.Message(lblMessage,"Username or email is already registered.",true);}
    }
}
