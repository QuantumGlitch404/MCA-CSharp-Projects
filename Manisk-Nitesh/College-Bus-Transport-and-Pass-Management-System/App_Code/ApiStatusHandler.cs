using System;
using System.Web;
public class ApiStatusHandler:IHttpHandler
{
    public bool IsReusable{get{return false;}}
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType="application/json";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        string header=context.Request.Headers["Authorization"]??"";
        int id=header.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)?ApiTokens.Verify(header.Substring(7).Trim()):0;
        var account=id>0?AccountService.ById(id):null;
        if(account==null){context.Response.StatusCode=401;context.Response.Write("{\"error\":\"Unauthorized\"}");return;}
        if(Convert.ToString(account["UserRole"])!="Admin")
        {context.Response.Write("{\"status\":\"ok\",\"role\":\"Member\"}");return;}
        var result=new {
            status="ok",role="Admin",buses=Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Buses")),
            routes=Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Routes WHERE IsActive=1")),
            students=Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Students WHERE IsActive=1")),
            passes=Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.BusPasses"))
        };
        context.Response.Write(ExternalIntegrations.Json.Serialize(result));
    }
}
