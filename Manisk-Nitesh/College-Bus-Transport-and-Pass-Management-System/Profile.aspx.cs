using System;
using System.Web;
using System.Data.SqlClient;
public partial class UserProfilePage:PortalPage
{
    protected void Page_Load(object sender,EventArgs e)
    {
        if(!IsPostBack)Bind();
    }
    private void Bind()
    {
        var r=AccountService.ById(AccountService.CurrentUserId);if(r==null)return;
        txtUser.Text=Convert.ToString(r["Username"]);
        txtDisplay.Text=r["DisplayName"]==DBNull.Value ? "" : Convert.ToString(r["DisplayName"]);
        txtEmail.Text=r["Email"]==DBNull.Value ? "" : Convert.ToString(r["Email"]);
        lit2FA.Text=Convert.ToBoolean(r["TwoFactorEnabled"])?"<p class='notice'>Two-factor authentication is enabled.</p>":"<p class='page-note'>Two-factor authentication is currently disabled.</p>";
    }
    protected void btnProfile_Click(object sender,EventArgs e)
    {
        try
        {
            string name=Input.Required(txtDisplay.Text,"Display name",100),email=AccountService.ValidEmail(txtEmail.Text);
            Db.Run("UPDATE dbo.Users SET DisplayName=@n,Email=@e WHERE UserId=@id",Db.P("@n",name),Db.P("@e",email),Db.P("@id",AccountService.CurrentUserId));
            Input.Message(lblProfile,"Profile saved.",false);
        }
        catch(ArgumentException ex){Input.Message(lblProfile,ex.Message,true);}
        catch(SqlException){Input.Message(lblProfile,"Email already in use.",true);}
    }
    protected void btnPassword_Click(object sender,EventArgs e)
    {
        try{AccountService.ChangePassword(AccountService.CurrentUserId,txtOld.Text,txtNew.Text);Input.Message(lblPassword,"Password changed.",false);}
        catch(ArgumentException ex){Input.Message(lblPassword,ex.Message,true);}
    }
    protected void btnBegin2FA_Click(object sender,EventArgs e)
    {
        var r=AccountService.ById(AccountService.CurrentUserId);
        if(Convert.ToBoolean(r["TwoFactorEnabled"])) {Input.Message(lblTotp,"Disable current two-factor authentication before replacing it.",true);return;}
        string secret=Totp.NewSecret();Session["PendingTotpSetup"]=secret;txtTotpKey.Text=secret;
        Input.Message(lblTotp,"Setup key generated. Add it to your authenticator, then confirm the current code.",false);
    }
    protected void btnEnable2FA_Click(object sender,EventArgs e)
    {
        string secret=Session["PendingTotpSetup"] as string;
        if(String.IsNullOrEmpty(secret)||!Totp.Verify(secret,txtTotpCode.Text.Trim())){Input.Message(lblTotp,"Generate a setup key and enter a valid current code.",true);return;}
        Db.Run("UPDATE dbo.Users SET TotpSecret=@secret,TwoFactorEnabled=1 WHERE UserId=@id AND TwoFactorEnabled=0",Db.P("@secret",Totp.Protect(secret)),Db.P("@id",AccountService.CurrentUserId));
        Session.Remove("PendingTotpSetup");txtTotpKey.Text="";Input.Message(lblTotp,"Two-factor authentication enabled.",false);Bind();
    }
    protected void btnDisable2FA_Click(object sender,EventArgs e)
    {
        var r=AccountService.ById(AccountService.CurrentUserId);
        if(r==null||!Convert.ToBoolean(r["TwoFactorEnabled"])||r["TotpSecret"]==DBNull.Value){Input.Message(lblTotp,"Two-factor authentication is already disabled.",true);return;}
        if(!Totp.Verify(Totp.Unprotect((byte[])r["TotpSecret"]),txtTotpCode.Text.Trim())){Input.Message(lblTotp,"Valid current authenticator code required.",true);return;}
        Db.Run("UPDATE dbo.Users SET TwoFactorEnabled=0,TotpSecret=NULL WHERE UserId=@id",Db.P("@id",AccountService.CurrentUserId));
        Input.Message(lblTotp,"Two-factor authentication disabled.",false);Bind();
    }
    protected void btnJwt_Click(object sender,EventArgs e)
    {
        try
        {
            var r=AccountService.ById(AccountService.CurrentUserId);
            txtJwt.Text=ApiTokens.Issue(AccountService.CurrentUserId,Convert.ToString(r["UserRole"]));
            Input.Message(lblJwt,"Token expires in 15 minutes.",false);
        }
        catch(InvalidOperationException ex){Input.Message(lblJwt,ex.Message,true);}
    }
}
