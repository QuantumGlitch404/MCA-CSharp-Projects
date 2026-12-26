using System;
using System.Data;
using System.Security.Cryptography;

public static class Authentication
{
    public static bool CheckCredentials(string username, string password)
    {
        if (String.IsNullOrWhiteSpace(username) || String.IsNullOrEmpty(password)) return false;
        var users = Db.Table(@"SELECT PasswordHash, PasswordSalt, Iterations FROM dbo.Users
                             WHERE Username = @name AND IsActive = 1", Db.P("@name", username.Trim()));
        if (users.Rows.Count != 1) return false;

        var row = users.Rows[0];
        var expected = (byte[])row["PasswordHash"];
        var salt = (byte[])row["PasswordSalt"];
        var iterations = Convert.ToInt32(row["Iterations"]);
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
        {
            byte[] actual = pbkdf2.GetBytes(expected.Length);
            int difference = 0;
            for (int i = 0; i < actual.Length; i++) difference |= actual[i] ^ expected[i];
            return difference == 0;
        }
    }
}
