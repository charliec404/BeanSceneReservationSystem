using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BeanSceneReservationSystem.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var smtpEmail = _configuration["EmailSettings:Email"];
            var smtpPassword = _configuration["EmailSettings:Password"];

            using var message = new MailMessage();
            message.From = new MailAddress(smtpEmail!);
            message.To.Add(email);
            message.Subject = subject;
            message.Body = htmlMessage;
            message.IsBodyHtml = true;

            using var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(smtpEmail, smtpPassword);

            await client.SendMailAsync(message);
        }
    }
}