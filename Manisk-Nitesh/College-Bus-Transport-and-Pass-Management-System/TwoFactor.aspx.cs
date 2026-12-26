using System;
using System.Web.UI;
public partial class TwoFactor: Page
{
    protected void Page_Load(object sender,EventArgs e)
    {
        if(Session["Pending2FA"]==null){Response.Redirect("~/Login.aspx");return;}
    }
    protected void btnVerify_Click(object sender,EventArgs e)
    {
        if(Session["Pending2FA"]==null)return;
        int attempt=Convert.ToInt32(Session["2FAAttempts"]??0)+1;
        Session["2FAAttempts"]=attempt;
        if(attempt>5){Session.Remove("Pending2FA");Input.Message(lblMessage,"Too many attempts. Sign in again.",true);return;}
        var user=AccountService.ById(Convert.ToInt32(Session["Pending2FA"]));
        if(user==null || !Convert.ToBoolean(user["TwoFactorEnabled"]) || user["TotpSecret"]==DBNull.Value)
        {Input.Message(lblMessage,"Two-factor setup is unavailable.",true);return;}
        if(!Totp.Verify(Totp.Unprotect((byte[])user["TotpSecret"]),txtCode.Text.Trim()))
        {Input.Message(lblMessage,"Invalid or expired code.",true);return;}
        AccountService.FinishSignIn(user);
    }
}
