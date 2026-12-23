using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;

namespace InventoryManagementSystem.Api
{
    public class AuthHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            JavaScriptSerializer serializer = new JavaScriptSerializer();

            if (!context.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 405;
                context.Response.Write(serializer.Serialize(new { success = false, message = "Method not allowed. Use POST." }));
                return;
            }

            string username = string.Empty;
            string password = string.Empty;

            // Try reading from JSON body
            try
            {
                using (StreamReader reader = new StreamReader(context.Request.InputStream))
                {
                    string body = reader.ReadToEnd();
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var dict = serializer.Deserialize<Dictionary<string, string>>(body);
                        if (dict != null)
                        {
                            if (dict.ContainsKey("username")) username = dict["username"];
                            if (dict.ContainsKey("password")) password = dict["password"];
                        }
                    }
                }
            }
            catch { }

            // Fallback to form parameters
            if (string.IsNullOrEmpty(username)) username = context.Request.Form["username"];
            if (string.IsNullOrEmpty(password)) password = context.Request.Form["password"];

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                context.Response.StatusCode = 400;
                context.Response.Write(serializer.Serialize(new { success = false, message = "Username and password are required." }));
                return;
            }

            try
            {
                string hash = DBConnection.ComputeSHA256Hash(password);

                string query = @"
                    SELECT UserID, Username, Role, FullName, Email 
                    FROM dbo.Users 
                    WHERE (Username = @Username OR Email = @Username) 
                      AND PasswordHash = @PasswordHash";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = username },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = hash }
                };

                DataTable dt = DBConnection.ExecuteDataTable(query, p);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int userId = Convert.ToInt32(row["UserID"]);
                    string uname = row["Username"].ToString();
                    string role = row["Role"].ToString();
                    string fullName = row["FullName"] != DBNull.Value ? row["FullName"].ToString() : uname;
                    string email = row["Email"] != DBNull.Value ? row["Email"].ToString() : "";

                    // Generate JWT token
                    string token = JwtManager.GenerateToken(userId, uname, role, 60);

                    context.Response.StatusCode = 200;
                    context.Response.Write(serializer.Serialize(new
                    {
                        success = true,
                        token = token,
                        tokenType = "Bearer",
                        expiresIn = 3600,
                        user = new
                        {
                            userId = userId,
                            username = uname,
                            role = role,
                            fullName = fullName,
                            email = email
                        }
                    }));
                }
                else
                {
                    context.Response.StatusCode = 401;
                    context.Response.Write(serializer.Serialize(new { success = false, message = "Invalid credentials." }));
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.Write(serializer.Serialize(new { success = false, message = "Server error: " + ex.Message }));
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
