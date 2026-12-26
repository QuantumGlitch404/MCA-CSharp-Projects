using System;
using System.Web.UI;
using System.Collections.Generic;
using System.Net;
using System.IO;
public partial class GoogleAuth:Page
{
    protected void Page_Load(object sender,EventArgs e)
    {
        if(!ExternalIntegrations.GoogleReady)
        {lblMessage.Text="Google OAuth is not configured. Use a local account or configure CAMPUS_GOOGLE_CLIENT_ID and CAMPUS_GOOGLE_CLIENT_SECRET.";return;}
        try
        {
            string state=Request.QueryString["state"],code=Request.QueryString["code"];
            if(String.IsNullOrEmpty(state)&&String.IsNullOrEmpty(code))
            {
                state=ExternalIntegrations.RandomState();Session["GoogleState"]=state;
                string redirect=ExternalIntegrations.GoogleRedirectUri(Request);
                string url="https://accounts.google.com/o/oauth2/v2/auth?response_type=code&scope=openid%20email%20profile"+
                "&client_id="+ExternalIntegrations.Url(ExternalIntegrations.Setting("CAMPUS_GOOGLE_CLIENT_ID"))+
                "&redirect_uri="+ExternalIntegrations.Url(redirect)+"&state="+ExternalIntegrations.Url(state);
                Response.Redirect(url,false);Context.ApplicationInstance.CompleteRequest();return;
            }
            if(String.IsNullOrEmpty(code)||!ExternalIntegrations.Equal(Convert.ToString(Session["GoogleState"]),state))
                throw new ArgumentException("OAuth security check failed. Restart Google sign-in.");
            Session.Remove("GoogleState");
            string body="code="+ExternalIntegrations.Url(code)+"&client_id="+ExternalIntegrations.Url(ExternalIntegrations.Setting("CAMPUS_GOOGLE_CLIENT_ID"))+
                "&client_secret="+ExternalIntegrations.Url(ExternalIntegrations.Setting("CAMPUS_GOOGLE_CLIENT_SECRET"))+
                "&redirect_uri="+ExternalIntegrations.Url(ExternalIntegrations.GoogleRedirectUri(Request))+"&grant_type=authorization_code";
            var token=ExternalIntegrations.Parse(ExternalIntegrations.HttpForm("https://oauth2.googleapis.com/token",body));
            string idToken=ExternalIntegrations.Value(token,"id_token");
            if(String.IsNullOrEmpty(idToken))throw new ArgumentException("Google did not provide an identity token.");
            var request=(HttpWebRequest)WebRequest.Create("https://oauth2.googleapis.com/tokeninfo?id_token="+ExternalIntegrations.Url(idToken));
            request.Timeout=12000;
            Dictionary<string,object> identity;
            using(var response=request.GetResponse())using(var reader=new StreamReader(response.GetResponseStream()))identity=ExternalIntegrations.Parse(reader.ReadToEnd());
            string aud=ExternalIntegrations.Value(identity,"aud"),issuer=ExternalIntegrations.Value(identity,"iss"),emailVerified=ExternalIntegrations.Value(identity,"email_verified");
            if(aud!=ExternalIntegrations.Setting("CAMPUS_GOOGLE_CLIENT_ID") || (issuer!="accounts.google.com" && issuer!="https://accounts.google.com") || !emailVerified.Equals("true",StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Google identity validation failed.");
            long expires;if(!Int64.TryParse(ExternalIntegrations.Value(identity,"exp"),out expires) || expires<=DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                throw new ArgumentException("Google identity token expired.");
            var user=AccountService.GoogleMember(ExternalIntegrations.Value(identity,"sub"),ExternalIntegrations.Value(identity,"email"),
                String.IsNullOrWhiteSpace(ExternalIntegrations.Value(identity,"name")) ? ExternalIntegrations.Value(identity,"email") : ExternalIntegrations.Value(identity,"name"));
            AccountService.BeginSignIn(user);
        }
        catch(Exception){lblMessage.Text="Google sign-in failed. Check the registered localhost redirect URI and OAuth configuration, or use password login.";}
    }
}
