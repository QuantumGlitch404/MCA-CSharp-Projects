using System;
using System.Collections.Generic;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace InventoryManagementSystem
{
    /// <summary>
    /// RFC 7519 JSON Web Token (JWT) Manager using HMAC-SHA256 (HS256)
    /// Provides token generation, parsing, and cryptographically secure signature verification.
    /// Fully self-contained without external dependencies.
    /// </summary>
    public static class JwtManager
    {
        private static string GetSecretKey()
        {
            string secret = ConfigurationManager.AppSettings["JwtSecretKey"];
            if (string.IsNullOrEmpty(secret))
            {
                secret = "CHANGE_THIS_TO_A_SECURE_RANDOM_KEY_IN_PRODUCTION";
            }
            return secret;
        }

        private static string GetIssuer()
        {
            return ConfigurationManager.AppSettings["JwtIssuer"] ?? "InventoryProAuth";
        }

        private static string GetAudience()
        {
            return ConfigurationManager.AppSettings["JwtAudience"] ?? "InventoryProUsers";
        }

        /// <summary>
        /// Generates a signed JWT token containing standard claims.
        /// </summary>
        public static string GenerateToken(int userId, string username, string role, int? expirationMinutes = null)
        {
            int expMin = expirationMinutes ?? Convert.ToInt32(ConfigurationManager.AppSettings["JwtExpirationMinutes"] ?? "60");

            var header = new Dictionary<string, object>
            {
                { "alg", "HS256" },
                { "typ", "JWT" }
            };

            long nowSeconds = ToUnixTimestamp(DateTime.UtcNow);
            long expSeconds = ToUnixTimestamp(DateTime.UtcNow.AddMinutes(expMin));

            var payload = new Dictionary<string, object>
            {
                { "iss", GetIssuer() },
                { "aud", GetAudience() },
                { "sub", username },
                { "userid", userId },
                { "role", role },
                { "iat", nowSeconds },
                { "exp", expSeconds }
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string headerJson = serializer.Serialize(header);
            string payloadJson = serializer.Serialize(payload);

            string encodedHeader = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
            string encodedPayload = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));

            string stringToSign = encodedHeader + "." + encodedPayload;
            string signature = ComputeHmacSha256(stringToSign, GetSecretKey());

            return stringToSign + "." + signature;
        }

        /// <summary>
        /// Validates a JWT token's signature, issuer, audience, and expiration.
        /// Returns true if valid, and outputs the claims payload dictionary.
        /// </summary>
        public static bool ValidateToken(string token, out Dictionary<string, object> claims, out string errorMessage)
        {
            claims = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(token))
            {
                errorMessage = "Token is empty.";
                return false;
            }

            string[] parts = token.Split('.');
            if (parts.Length != 3)
            {
                errorMessage = "Invalid JWT token structure.";
                return false;
            }

            string encodedHeader = parts[0];
            string encodedPayload = parts[1];
            string signature = parts[2];

            // 1. Verify signature
            string stringToSign = encodedHeader + "." + encodedPayload;
            string expectedSignature = ComputeHmacSha256(stringToSign, GetSecretKey());

            if (!CryptographicEquals(signature, expectedSignature))
            {
                errorMessage = "Invalid token signature.";
                return false;
            }

            // 2. Decode payload
            try
            {
                byte[] payloadBytes = Base64UrlDecode(encodedPayload);
                string payloadJson = Encoding.UTF8.GetString(payloadBytes);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                claims = serializer.Deserialize<Dictionary<string, object>>(payloadJson);

                if (claims == null)
                {
                    errorMessage = "Failed to deserialize claims.";
                    return false;
                }

                // 3. Verify expiration
                if (claims.ContainsKey("exp"))
                {
                    long expSeconds = Convert.ToInt64(claims["exp"]);
                    long currentSeconds = ToUnixTimestamp(DateTime.UtcNow);
                    if (currentSeconds > expSeconds)
                    {
                        errorMessage = "Token has expired.";
                        return false;
                    }
                }

                // 4. Verify Issuer & Audience if present
                if (claims.ContainsKey("iss") && claims["iss"].ToString() != GetIssuer())
                {
                    errorMessage = "Token issuer mismatch.";
                    return false;
                }

                if (claims.ContainsKey("aud") && claims["aud"].ToString() != GetAudience())
                {
                    errorMessage = "Token audience mismatch.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Token parsing error: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Computes Base64Url-encoded HMAC-SHA256 signature
        /// </summary>
        public static string ComputeHmacSha256(string input, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);

            using (HMACSHA256 hmac = new HMACSHA256(keyBytes))
            {
                byte[] hash = hmac.ComputeHash(inputBytes);
                return Base64UrlEncode(hash);
            }
        }

        /// <summary>
        /// Constant-time string equality comparison to prevent timing attacks
        /// </summary>
        private static bool CryptographicEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;

            int result = 0;
            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }

        public static string Base64UrlEncode(byte[] input)
        {
            string output = Convert.ToBase64String(input);
            output = output.Split('=')[0]; // Remove padding
            output = output.Replace('+', '-'); // 62nd char of encoding
            output = output.Replace('/', '_'); // 63rd char of encoding
            return output;
        }

        public static byte[] Base64UrlDecode(string input)
        {
            string output = input;
            output = output.Replace('-', '+');
            output = output.Replace('_', '/');
            switch (output.Length % 4)
            {
                case 0: break;
                case 2: output += "=="; break;
                case 3: output += "="; break;
                default: throw new FormatException("Illegal base64url string!");
            }
            return Convert.FromBase64String(output);
        }

        private static long ToUnixTimestamp(DateTime dateTime)
        {
            return (long)(dateTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }
    }
}
