using System;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;
public static class Totp
{
    private const string Alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
    public static string NewSecret()
    {
        byte[] b=new byte[20];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);return Encode(b);
    }
    private static string Encode(byte[] bytes)
    {
        StringBuilder output=new StringBuilder();int buffer=0,bits=0;
        foreach(byte b in bytes){buffer=(buffer<<8)|b;bits+=8;while(bits>=5){bits-=5;output.Append(Alphabet[(buffer>>bits)&31]);}}
        if(bits>0)output.Append(Alphabet[(buffer<<(5-bits))&31]);return output.ToString();
    }
    private static byte[] Decode(string s)
    {
        var bytes=new System.Collections.Generic.List<byte>();int buffer=0,bits=0;
        foreach(char c in s.ToUpperInvariant()){int x=Alphabet.IndexOf(c);if(x<0)throw new ArgumentException("Invalid authenticator secret.");
          buffer=(buffer<<5)|x;bits+=5;if(bits>=8){bits-=8;bytes.Add((byte)((buffer>>bits)&255));}}
        return bytes.ToArray();
    }
    // ASP.NET MachineKey provides authenticated encryption without a separate
    // System.Security assembly reference. Keep this purpose constant so
    // existing MachineKey-protected secrets remain readable.
    private static readonly string[] ProtectionPurposes = { "CampusTransit", "TotpSecret", "v1" };

    public static byte[] Protect(string secret)
    {
        if (String.IsNullOrWhiteSpace(secret))
            throw new ArgumentException("Authenticator secret is required.", "secret");
        return MachineKey.Protect(Encoding.UTF8.GetBytes(secret), ProtectionPurposes);
    }
    public static string Unprotect(byte[] protectedData)
    {
        if (protectedData == null || protectedData.Length == 0)
            throw new ArgumentException("Protected authenticator secret is required.", "protectedData");
        var bytes = MachineKey.Unprotect(protectedData, ProtectionPurposes);
        if (bytes == null)
            throw new System.Security.Cryptography.CryptographicException("Authenticator secret could not be decrypted.");
        return Encoding.UTF8.GetString(bytes);
    }
    public static bool Verify(string secret,string submitted)
    {
        if(submitted==null || !System.Text.RegularExpressions.Regex.IsMatch(submitted,@"^\d{6}$"))return false;
        long t=(long)(DateTime.UtcNow-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds/30;
        for(long i=t-1;i<=t+1;i++)if(Code(secret,i)==submitted)return true;
        return false;
    }
    private static string Code(string secret,long step)
    {
        byte[] key=Decode(secret),counter=BitConverter.GetBytes(System.Net.IPAddress.HostToNetworkOrder(step));
        using(var mac=new HMACSHA1(key))
        {
            var hash=mac.ComputeHash(counter);int offset=hash[hash.Length-1]&0xf;
            int n=((hash[offset]&0x7f)<<24)|((hash[offset+1]&255)<<16)|((hash[offset+2]&255)<<8)|(hash[offset+3]&255);
            return (n%1000000).ToString("D6");
        }
    }
}
