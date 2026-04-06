using System;
using System.Net;
using System.Net.Mail;

namespace Common
{
    public class MailHelper
    {
        public static bool SendMail(string toEmail, string subject, string body)
        {
            try
            {
                string fromEmail = "hydrajr57@gmail.com";
                string fromPassword = "nydv jrkn cjsp xcju";

                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(fromEmail, fromPassword)
                };

                var message = new MailMessage(fromEmail, toEmail, subject, body);
                smtp.Send(message);
                return true;
            }
            catch (SmtpException ex)
            {
                Console.WriteLine("❌ SMTP lỗi: " + ex.Message);
                Console.WriteLine("🔧 Status: " + ex.StatusCode);
                if (ex.InnerException != null)
                    Console.WriteLine("➡ Inner: " + ex.InnerException.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("💥 Lỗi khác: " + ex.Message);
                return false;
            }
        }
    }
}
