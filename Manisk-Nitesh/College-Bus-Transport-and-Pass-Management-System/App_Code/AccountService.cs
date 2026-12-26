using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;

public static class AccountService
{
    public static DataRow ByUsername(string username)
    {
        var t = Db.Table("SELECT * FROM dbo.Users WHERE Username=@u AND IsActive=1", Db.P("@u",username));
        return t.Rows.Count==1 ? t.Rows[0] : null;
    }
    public static DataRow ById(int id)
    {
        var t = Db.Table("SELECT * FROM dbo.Users WHERE UserId=@id AND IsActive=1", Db.P("@id",id));
        return t.Rows.Count==1 ? t.Rows[0] : null;
    }
    public static int CurrentUserId
    {
        get
        {
            if (HttpContext.Current.User==null || !HttpContext.Current.User.Identity.IsAuthenticated) return 0;
            var r=ByUsername(HttpContext.Current.User.Identity.Name);
            return r==null ? 0 : Convert.ToInt32(r["UserId"]);
        }
    }
    public static bool IsAdmin
    {
        get
        {
            if (HttpContext.Current.User==null || !HttpContext.Current.User.Identity.IsAuthenticated) return false;
            var r=ByUsername(HttpContext.Current.User.Identity.Name);
            return r!=null && Convert.ToString(r["UserRole"])=="Admin";
        }
    }
    public static string ValidEmail(string email)
    {
        email=(email??"").Trim();
        if(email.Length>254 || !Regex.IsMatch(email,@"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            throw new ArgumentException("Enter a valid email address.");
        return email;
    }
    public static void PasswordRules(string password)
    {
        if(password==null || password.Length<10 || password.Length>128 || !Regex.IsMatch(password,@"[A-Za-z]") || !Regex.IsMatch(password,@"\d"))
            throw new ArgumentException("Password needs 10-128 characters, including letters and numbers.");
    }
    private static byte[] RandomBytes(int n)
    {
        byte[] b=new byte[n];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);return b;
    }
    private static byte[] HashPassword(string password, byte[] salt)
    {
        using(var pbkdf=new Rfc2898DeriveBytes(password,salt,200000,HashAlgorithmName.SHA256))
            return pbkdf.GetBytes(32);
    }
    public static int Register(string username,string display,string email,string password)
    {
        username=Input.Required(username,"Username",50);
        if(!Regex.IsMatch(username,@"^[A-Za-z][A-Za-z0-9_]{2,49}$")) throw new ArgumentException("Username must start with a letter and contain 3-50 letters, digits or underscores.");
        display=Input.Required(display,"Name",100);email=ValidEmail(email);PasswordRules(password);
        var salt=RandomBytes(16);var hash=HashPassword(password,salt);
        object result=Db.Scalar(@"INSERT dbo.Users(Username,PasswordHash,PasswordSalt,Iterations,IsActive,Email,DisplayName,UserRole)
            OUTPUT INSERTED.UserId VALUES(@u,@h,@s,200000,1,@email,@display,'Member')",
            Db.P("@u",username),Db.P("@h",hash),Db.P("@s",salt),Db.P("@email",email),Db.P("@display",display));
        return Convert.ToInt32(result);
    }
    public static void ChangePassword(int id,string oldPassword,string newPassword)
    {
        var r=ById(id);if(r==null || !Authentication.CheckCredentials(Convert.ToString(r["Username"]),oldPassword))
           throw new ArgumentException("Current password is incorrect.");
        PasswordRules(newPassword);
        var salt=RandomBytes(16);var hash=HashPassword(newPassword,salt);
        Db.Run("UPDATE dbo.Users SET PasswordHash=@h,PasswordSalt=@s,Iterations=200000 WHERE UserId=@id",
            Db.P("@h",hash),Db.P("@s",salt),Db.P("@id",id));
    }
    public static void BeginSignIn(DataRow account)
    {
        if(account==null)throw new ArgumentException("Account unavailable.");
        var ctx=HttpContext.Current;int id=Convert.ToInt32(account["UserId"]);
        ctx.Session.Remove("Pending2FA");
        if(Convert.ToBoolean(account["TwoFactorEnabled"]))
        {
            ctx.Session["Pending2FA"]=id;
            ctx.Session["2FAAttempts"]=0;
            ctx.Response.Redirect("~/TwoFactor.aspx",false);
            ctx.ApplicationInstance.CompleteRequest();
            return;
        }
        FinishSignIn(account);
    }
    public static void FinishSignIn(DataRow account)
    {
        var ctx=HttpContext.Current;
        ctx.Session.Remove("Pending2FA");ctx.Session.Remove("2FAAttempts");
        string username=Convert.ToString(account["Username"]);
        FormsAuthentication.SetAuthCookie(username,false);
        ctx.Response.Redirect(Convert.ToString(account["UserRole"])=="Admin" ? "~/Dashboard.aspx" : "~/Profile.aspx",false);
        ctx.ApplicationInstance.CompleteRequest();
    }
    public static DataRow GoogleMember(string subject,string email,string display)
    {
        if(!Regex.IsMatch(subject??"",@"^[0-9]{5,128}$"))throw new ArgumentException("Google identity unavailable.");
        email=ValidEmail(email);display=Input.Required(display,"Display name",100);
        var t=Db.Table("SELECT * FROM dbo.Users WHERE GoogleSubject=@sub AND IsActive=1",Db.P("@sub",subject));
        if(t.Rows.Count>0)return t.Rows[0];
        // Never auto-link by matching email: existing admin accounts must not be claimable.
        if(Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Users WHERE Email=@e",Db.P("@e",email)))>0)
            throw new ArgumentException("Email already has a local account. Sign in using its password.");
        var salt=RandomBytes(16);var hash=RandomBytes(32);
        string user="google_"+subject;
        if(user.Length>50)user="google_"+subject.Substring(0,43);
        int id=Convert.ToInt32(Db.Scalar(@"INSERT dbo.Users(Username,PasswordHash,PasswordSalt,Iterations,Email,DisplayName,UserRole,GoogleSubject)
          OUTPUT INSERTED.UserId VALUES(@u,@hash,@salt,200000,@email,@display,'Member',@sub)",
          Db.P("@u",user),Db.P("@hash",hash),Db.P("@salt",salt),Db.P("@email",email),Db.P("@display",display),Db.P("@sub",subject)));
        return ById(id);
    }
}
