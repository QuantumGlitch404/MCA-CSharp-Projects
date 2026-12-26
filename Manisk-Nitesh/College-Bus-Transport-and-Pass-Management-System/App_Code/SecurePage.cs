using System;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;

public class SecurePage : Page
{
    // Persist a random token in ASP.NET session state so ViewStateUserKey stays
    // the same between the initial GET and subsequent button/filter postbacks.
    // Reading Session.SessionID without storing session data does not reliably
    // establish a persistent session cookie in cookie-based session mode.
    private const string ViewStateKeySessionName = "CampusTransit.ViewStateUserKey";

    protected override void OnPreInit(EventArgs e)
    {
        if (Session == null)
            throw new InvalidOperationException("Session state is required for Web Forms ViewState protection.");

        var key = Session[ViewStateKeySessionName] as string;
        if (String.IsNullOrEmpty(key))
        {
            var randomBytes = new byte[32];
            using (var random = RandomNumberGenerator.Create())
                random.GetBytes(randomBytes);

            key = Convert.ToBase64String(randomBytes);
            // This write ensures ASP.NET persists the session across requests.
            Session[ViewStateKeySessionName] = key;
        }

        // Must be assigned before Init/ViewState is loaded on every request.
        // Do not turn off ViewState MAC validation to suppress the exception.
        ViewStateUserKey = key;
        base.OnPreInit(e);
    }
    protected override void OnLoad(EventArgs e)
    {
        if (!AccountService.IsAdmin)
        {
            Response.Redirect(User != null && User.Identity.IsAuthenticated ? "~/Profile.aspx" : "~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        base.OnLoad(e);
    }
}
