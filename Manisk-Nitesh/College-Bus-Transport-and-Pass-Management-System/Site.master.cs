using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;

public partial class SiteMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string username = Page.User.Identity.IsAuthenticated
            ? Page.User.Identity.Name
            : "Administrator";

        // The database username remains unchanged; only its display case changes.
        string displayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(username.ToLowerInvariant());
        litCurrentUser.Text = HttpUtility.HtmlEncode(displayName);
        litUserInitial.Text = HttpUtility.HtmlEncode(displayName.Substring(0, 1).ToUpperInvariant());
        litPageName.Text = HttpUtility.HtmlEncode(Page.Title);

        bool admin=AccountService.IsAdmin;
        adminNavigation.Visible=admin;
        adminTools.Visible=admin;
        var account=AccountService.ByUsername(Page.User.Identity.Name);
        if(account!=null && account["DisplayName"]!=DBNull.Value && !String.IsNullOrWhiteSpace(Convert.ToString(account["DisplayName"])))
        {
            displayName=Convert.ToString(account["DisplayName"]);
            litCurrentUser.Text=HttpUtility.HtmlEncode(displayName);
            litUserInitial.Text=HttpUtility.HtmlEncode(displayName.Substring(0,1).ToUpperInvariant());
        }
        litRole.Text=admin ? "Administrator" : "Member";
        int unread=Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Notifications WHERE UserId=@id AND IsRead=0",Db.P("@id",AccountService.CurrentUserId)));
        litUnread.Text=unread>0 ? " ("+unread+")" : "";
        var navigation = new Dictionary<string, HtmlAnchor>(StringComparer.OrdinalIgnoreCase)
        {
            { "Dashboard.aspx", navDashboard },
            { "Buses.aspx", navBuses },
            { "Routes.aspx", navRoutes },
            { "Stops.aspx", navStops },
            { "Students.aspx", navStudents },
            { "Requests.aspx", navRequests },
            { "Passes.aspx", navPasses },
            { "Reports.aspx", navReports },
            { "Profile.aspx", navProfile },{ "Notifications.aspx", navNotifications },
            { "Tickets.aspx", navTickets },{ "AiAssistant.aspx", navAi },
            { "ImportExport.aspx", navImportExport },{ "Payments.aspx", navPayments }
        };

        HtmlAnchor activeLink;
        string pageName = Path.GetFileName(Page.AppRelativeVirtualPath);
        if (navigation.TryGetValue(pageName, out activeLink))
        {
            activeLink.Attributes["class"] = "active";
            activeLink.Attributes["aria-current"] = "page";
        }
    }
}
