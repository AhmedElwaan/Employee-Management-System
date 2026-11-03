using Demo.DAL.Models;
using System.Net;
using System.Net.Mail;

namespace Demo.PL.Controllers.Helpers
{
    public static class EmailSettings
    {
        public static void SendEmail(Email email)
        {
            var client = new SmtpClient("smtp.gmail.com" , 587);
            client.Credentials = new NetworkCredential("aelwan030@gmail.com", "123789QQbad");
            client.EnableSsl = true;
            client.Send("aelwan030@gmail.com", email.To, email.Subject, email.Body);

        }
    }
}
