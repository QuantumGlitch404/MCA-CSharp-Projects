using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
public static class ApiTokens
{
    private static readonly JsonCodec Json=new JsonCodec();
    public static bool Available { get {return Secret()!=null;} }
    private static byte[] Secret()
    {
        string s=Environment.GetEnvironmentVariable("CAMPUS_JWT_SECRET");
        if(String.IsNullOrEmpty(s))return null;
        try{byte[] b=Convert.FromBase64String(s);return b.Length>=32?b:null;}catch(FormatException){return null;}
    }
    private static string B64(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
    private static byte[] FromB64(string s){s=s.Replace('-','+').Replace('_','/');return Convert.FromBase64String(s.PadRight((s.Length+3)/4*4,'='));}
    private static long Now(){return (long)(DateTime.UtcNow-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds;}
    public static string Issue(int id,string role)
    {
        var secret=Secret();if(secret==null)throw new InvalidOperationException("JWT API is disabled. Configure CAMPUS_JWT_SECRET as 32+ random bytes encoded in Base64.");
        string header=B64(Encoding.UTF8.GetBytes(Json.Serialize(new {alg="HS256",typ="JWT"})));
        string payload=B64(Encoding.UTF8.GetBytes(Json.Serialize(new {iss="CampusTransit",aud="CampusTransitApi",sub=id.ToString(),role=role,iat=Now(),exp=Now()+900})));
        string data=header+"."+payload;using(var mac=new HMACSHA256(secret))return data+"."+B64(mac.ComputeHash(Encoding.ASCII.GetBytes(data)));
    }
    public static int Verify(string token)
    {
        var secret=Secret();if(secret==null || String.IsNullOrWhiteSpace(token))return 0;
        try
        {
            var parts=token.Split('.');if(parts.Length!=3)return 0;
            string data=parts[0]+"."+parts[1];byte[] received=FromB64(parts[2]),expected;
            using(var mac=new HMACSHA256(secret))expected=mac.ComputeHash(Encoding.ASCII.GetBytes(data));
            if(received.Length!=expected.Length)return 0;int diff=0;
            for(int i=0;i<expected.Length;i++)diff|=expected[i]^received[i];if(diff!=0)return 0;
            var h=Json.Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(FromB64(parts[0])));
            if(Convert.ToString(h["alg"])!="HS256")return 0;
            var p=Json.Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(FromB64(parts[1])));
            if(Convert.ToString(p["iss"])!="CampusTransit" || Convert.ToString(p["aud"])!="CampusTransitApi" || Convert.ToInt64(p["exp"])<Now())return 0;
            int id=Convert.ToInt32(p["sub"]);var user=AccountService.ById(id);
            if(user==null || Convert.ToString(user["UserRole"])!=Convert.ToString(p["role"]))return 0;
            return id;
        }
        catch(Exception){return 0;}
    }
}
