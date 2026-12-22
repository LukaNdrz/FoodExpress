using System.Net;
using System.Net.Mail;
using FoodExpress.Domain.Interfaces;

namespace FoodExpress.Infrastructure.Email
{
    public class EmailRepository : IEmailRepository
    {
        public void SendEmail(string to, string subject, string body)
        {
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential("stepacc210@gmail.com", "chpy ntyf pzdo pjyw");
            smtpClient.EnableSsl = true;

            MailMessage message = new MailMessage();
            message.From = new MailAddress("stepacc210@gmail.com");
            message.To.Add(to);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            smtpClient.Send(message);
        }
    }
}
