using System;
using System.Security.Cryptography;
using System.Web.UI;
public class PortalPage: Page
{
    protected override void OnPreInit(EventArgs e)
    {
        if(Session==null)throw new InvalidOperationException("Session required.");
        string key=Session["CampusTransit.ViewStateUserKey"] as string;
        if(String.IsNullOrEmpty(key))
        {
            byte[] bytes=new byte[32];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);
            key=Convert.ToBase64String(bytes);Session["CampusTransit.ViewStateUserKey"]=key;
        }
        ViewStateUserKey=key;base.OnPreInit(e);
    }
    protected override void OnLoad(EventArgs e)
    {
        if(AccountService.CurrentUserId==0)
        {
            Response.Redirect("~/Login.aspx",false);Context.ApplicationInstance.CompleteRequest();return;
        }
        base.OnLoad(e);
    }
}
