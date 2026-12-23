using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;

namespace InventoryManagementSystem
{
    /// <summary>
    /// Email & OTP Service for Two-Factor Authentication (2FA) and Password Resets
    /// Generates cryptographically secure random codes and handles SMTP delivery.
    /// </summary>
    public static class EmailService
    {
        /// <summary>
        /// Generates a cryptographically strong 6-digit numeric OTP code.
        /// </summary>
        public static string GenerateNumericOtp()
        {
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                byte[] bytes = new byte[4];
                rng.GetBytes(bytes);
                int value = BitConverter.ToInt32(bytes, 0) & 0x7FFFFFFF;
                int otp = (value % 900000) + 100000; // Strictly 6 digits (100000 - 999999)
                return otp.ToString();
            }
        }

        /// <summary>
        /// Sends a 2FA OTP verification code to the recipient email address.
        /// Returns true if sent successfully, or false if SMTP failed (e.g. offline dev).
        /// </summary>
        public static bool SendTwoFactorOtp(string recipientEmail, string recipientName, string otp, out string deliveryStatus)
        {
            string subject = "Your 2-Step Verification Code - Inventory Pro";
            string body = string.Format(@"
                <div style='font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <h2 style='color: #1a73e8; margin-top: 0;'>Inventory Pro Security</h2>
                    <p>Hello <strong>{0}</strong>,</p>
                    <p>Use the following 6-digit verification code to complete your two-step login:</p>
                    <div style='background-color: #f1f5f9; padding: 15px; text-align: center; border-radius: 6px; margin: 20px 0;'>
                        <span style='font-size: 32px; font-weight: bold; letter-spacing: 6px; color: #0f172a;'>{1}</span>
                    </div>
                    <p style='color: #64748b; font-size: 13px;'>This code is valid for 5 minutes. Do not share this code with anyone.</p>
                    <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 20px 0;' />
                    <p style='color: #94a3b8; font-size: 11px;'>If you did not attempt this login, please change your password immediately.</p>
                </div>", recipientName, otp);

            return SendHtmlEmail(recipientEmail, subject, body, out deliveryStatus);
        }

        /// <summary>
        /// Sends a dedicated One-Time Password (OTP) code for direct Login with Mail.
        /// </summary>
        public static bool SendLoginEmailOtp(string recipientEmail, string recipientName, string otp, out string deliveryStatus)
        {
            string subject = "Your Login Code - Sign in to Inventory Pro";
            string body = string.Format(@"
                <div style='font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <div style='text-align: center; margin-bottom: 20px;'>
                        <h2 style='color: #2563eb; margin: 0;'>Inventory Pro</h2>
                        <p style='color: #64748b; margin: 5px 0 0 0; font-size: 14px;'>Stock &amp; Inventory Management</p>
                    </div>
                    <p>Hello <strong>{0}</strong>,</p>
                    <p>You requested to sign in with your email address. Here is your 6-digit login verification code:</p>
                    <div style='background: linear-gradient(135deg, #eff6ff 0%, #dbeafe 100%); padding: 18px; text-align: center; border-radius: 8px; margin: 20px 0; border: 1px solid #bfdbfe;'>
                        <span style='font-size: 34px; font-weight: 800; letter-spacing: 8px; color: #1e40af;'>{1}</span>
                    </div>
                    <p style='color: #475569; font-size: 13px;'>This code is valid for <strong>5 minutes</strong>. Enter this code on the verification screen to access your dashboard.</p>
                    <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 20px 0;' />
                    <p style='color: #94a3b8; font-size: 11px;'>If you did not request this login code, you can safely disregard this email.</p>
                </div>", recipientName, otp);

            return SendHtmlEmail(recipientEmail, subject, body, out deliveryStatus);
        }

        /// <summary>
        /// Sends a Password Reset Link or OTP to the recipient email address.
        /// </summary>
        public static bool SendPasswordResetEmail(string recipientEmail, string recipientName, string resetToken, out string deliveryStatus)
        {
            string subject = "Password Reset Request - Inventory Pro";
            string body = string.Format(@"
                <div style='font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto; padding: 20px; border: 1px solid #e2e8f0; border-radius: 8px;'>
                    <h2 style='color: #1a73e8; margin-top: 0;'>Inventory Pro Password Reset</h2>
                    <p>Hello <strong>{0}</strong>,</p>
                    <p>We received a request to reset your password. Use the following reset verification code:</p>
                    <div style='background-color: #f1f5f9; padding: 15px; text-align: center; border-radius: 6px; margin: 20px 0;'>
                        <span style='font-size: 28px; font-weight: bold; letter-spacing: 4px; color: #0f172a;'>{1}</span>
                    </div>
                    <p style='color: #64748b; font-size: 13px;'>This code is valid for 15 minutes.</p>
                    <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 20px 0;' />
                    <p style='color: #94a3b8; font-size: 11px;'>If you did not request a password reset, you can safely ignore this email.</p>
                </div>", recipientName, resetToken);

            return SendHtmlEmail(recipientEmail, subject, body, out deliveryStatus);
        }

        private static bool SendHtmlEmail(string recipientEmail, string subject, string htmlBody, out string deliveryStatus)
        {
            try
            {
                string host = ConfigurationManager.AppSettings["SmtpHost"];
                string portStr = ConfigurationManager.AppSettings["SmtpPort"];
                string user = ConfigurationManager.AppSettings["SmtpUser"];
                string pass = ConfigurationManager.AppSettings["SmtpPassword"];
                string from = ConfigurationManager.AppSettings["SmtpFrom"] ?? "no-reply@inventorypro.com";
                bool enableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "true");

                // If SMTP password is not configured, notify that real credentials are needed
                if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(pass))
                {
                    deliveryStatus = "SMTP password is not set in Web.config. To receive OTP directly in your Gmail inbox, please set your Gmail App Password in Web.config.";
                    return false;
                }

                int port = 587;
                int.TryParse(portStr, out port);

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(from, "Inventory Pro Security");
                    mail.To.Add(recipientEmail);
                    mail.Subject = subject;
                    mail.Body = htmlBody;
                    mail.IsBodyHtml = true;

                    using (SmtpClient smtp = new SmtpClient(host, port))
                    {
                        smtp.Credentials = new NetworkCredential(user, pass);
                        smtp.EnableSsl = enableSsl;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.Timeout = 15000;
                        smtp.Send(mail);
                    }
                }

                deliveryStatus = "Email dispatched successfully to " + recipientEmail;
                return true;
            }
            catch (Exception ex)
            {
                deliveryStatus = "SMTP Delivery notice: " + ex.Message;
                return false;
            }
        }
    }
}
