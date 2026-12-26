using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

public static class ExternalIntegrations
{
    public static readonly JsonCodec Json=new JsonCodec();
    public static string Setting(string key){return Environment.GetEnvironmentVariable(key);}
    public static bool GoogleReady{get{return !String.IsNullOrWhiteSpace(Setting("CAMPUS_GOOGLE_CLIENT_ID")) && !String.IsNullOrWhiteSpace(Setting("CAMPUS_GOOGLE_CLIENT_SECRET"));}}
    public static bool RazorpayReady{get{return !String.IsNullOrWhiteSpace(Setting("CAMPUS_RAZORPAY_KEY_ID")) && !String.IsNullOrWhiteSpace(Setting("CAMPUS_RAZORPAY_KEY_SECRET"));}}
    public static bool AiReady{get{return !String.IsNullOrWhiteSpace(Setting("OPENAI_API_KEY"));}}
    public static string HttpJson(string method,string url,object json,string username,string password)
    {
        if(!url.StartsWith("https://",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("External service must use HTTPS.");
        var r=(HttpWebRequest)WebRequest.Create(url);
        r.Method=method;r.Timeout=12000;r.ReadWriteTimeout=12000;r.ContentType="application/json";
        if(username!=null)r.Headers[HttpRequestHeader.Authorization]="Basic "+Convert.ToBase64String(Encoding.UTF8.GetBytes(username+":"+password));
        if(json!=null)
        {
            var bytes=Encoding.UTF8.GetBytes(Json.Serialize(json));r.ContentLength=bytes.Length;
            using(var stream=r.GetRequestStream())stream.Write(bytes,0,bytes.Length);
        }
        using(var response=(HttpWebResponse)r.GetResponse())
        using(var reader=new StreamReader(response.GetResponseStream()))return reader.ReadToEnd();
    }
    public static string HttpForm(string url,string body)
    {
        var r=(HttpWebRequest)WebRequest.Create(url);r.Method="POST";r.ContentType="application/x-www-form-urlencoded";r.Timeout=12000;
        byte[] b=Encoding.UTF8.GetBytes(body);r.ContentLength=b.Length;
        using(var stream=r.GetRequestStream())stream.Write(b,0,b.Length);
        using(var result=r.GetResponse())using(var reader=new StreamReader(result.GetResponseStream()))return reader.ReadToEnd();
    }
    public static string RandomState()
    {
        var b=new byte[32];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);
        return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');
    }
    public static bool Equal(string a,string b)
    {
        if(String.IsNullOrEmpty(a)||String.IsNullOrEmpty(b)||a.Length!=b.Length)return false;
        int d=0;for(int i=0;i<a.Length;i++)d|=a[i]^b[i];return d==0;
    }
    public static string Url(string s){return HttpUtility.UrlEncode(s);}
    public static Dictionary<string,object> Parse(string s){return Json.Deserialize<Dictionary<string,object>>(s);}
    public static string Value(Dictionary<string,object> data,string key)
    {return data!=null && data.ContainsKey(key) ? Convert.ToString(data[key]) : "";}
    public static string GoogleRedirectUri(HttpRequest request)
    {return request.Url.GetLeftPart(UriPartial.Authority)+request.ApplicationPath.TrimEnd('/')+"/GoogleAuth.aspx";}
}
public static class AiService
{
    public static string Answer(string question)
    {
        if(String.IsNullOrWhiteSpace(question)||question.Length>600)throw new ArgumentException("Ask a question of up to 600 characters.");
        if(!ExternalIntegrations.AiReady)
            return "Online AI is not configured. For help with bus passes: open Transport Requests, approve a request, then open Bus Passes. For reports, select the Reports page. Set the OPENAI_API_KEY environment variable to enable live AI answers.";
        string model=ExternalIntegrations.Setting("CAMPUS_AI_MODEL");if(String.IsNullOrWhiteSpace(model))model="gpt-4o-mini";
        var payload=new {model=model,max_completion_tokens=280,messages=new object[]{
            new {role="system",content="You are a concise help assistant for a college bus transport management app. Explain workflows and navigation only. You have no access to real users, records, payments, or tickets. Do not claim to have changed any data. Do not solicit sensitive information."},
            new {role="user",content=question}}};
        // Uses a server-side key only. Never send database records or the API key to the browser.
        var req=(HttpWebRequest)WebRequest.Create("https://api.openai.com/v1/chat/completions");
        req.Method="POST";req.Timeout=15000;req.ContentType="application/json";
        req.Headers[HttpRequestHeader.Authorization]="Bearer "+ExternalIntegrations.Setting("OPENAI_API_KEY");
        var bytes=Encoding.UTF8.GetBytes(ExternalIntegrations.Json.Serialize(payload));req.ContentLength=bytes.Length;
        using(var stream=req.GetRequestStream())stream.Write(bytes,0,bytes.Length);
        using(var resp=req.GetResponse())using(var read=new StreamReader(resp.GetResponseStream()))
        {
            var obj=ExternalIntegrations.Parse(read.ReadToEnd());
            var choices=obj["choices"] as System.Collections.IList;
            if(choices==null||choices.Count<1)throw new InvalidOperationException("AI returned no answer.");
            var choice=(Dictionary<string,object>)choices[0];
            return ExternalIntegrations.Value((Dictionary<string,object>)choice["message"],"content");
        }
    }
}
