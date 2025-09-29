using MailKit.Net.Smtp;
using MimeKit;
using MyPortfolio.Models;
using Microsoft.Extensions.Options;

namespace MyPortfolio.Services
{
    public class EmailService : IEmailService
    {
        private readonly MailSettings _mailSettings;

        public EmailService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task SendEmailAsync(ContactMessage message)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Portfolio", _mailSettings.From));
            email.To.Add(MailboxAddress.Parse(_mailSettings.To));
            email.Subject = $"New Contact Message: {message.Subject}";

            email.Body = new TextPart("html")
            {
                Text = $@"
                    <h3>You have a new message from your Portfolio!</h3>
                    <p><strong>Name:</strong> {message.Name}</p>
                    <p><strong>Email:</strong> {message.Email}</p>
                    <p><strong>Subject:</strong> {message.Subject}</p>
                    <p><strong>Message:</strong><br/>{message.Message}</p>
                    <p><em>Received at {DateTime.Now}</em></p>"
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, _mailSettings.UseSSL);
            await smtp.AuthenticateAsync(_mailSettings.Username, _mailSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
