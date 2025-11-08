using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using WebsiteBanHang.Models;

namespace WebsiteBanHang.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;
        public EmailSender(IOptions<EmailSettings> settings) => _settings = settings.Value;

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = true,                         // Gmail bắt buộc
                UseDefaultCredentials = false,            // QUAN TRỌNG
                Credentials = new NetworkCredential(_settings.Email, _settings.Password),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 20000
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.Email, "Website CSES"),  // trùng tài khoản SMTP
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };
            message.To.Add(email);

            await client.SendMailAsync(message);
        }
    }
}
