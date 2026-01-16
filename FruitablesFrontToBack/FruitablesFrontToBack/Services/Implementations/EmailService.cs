using System;
using FruitablesFrontToBack.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;

namespace FruitablesFrontToBack.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void SendEmail(string to, string subject, string body)
        {
            var host = _configuration.GetValue<string>("Smtp:Host");
            var port = _configuration.GetValue<int>("Smtp:Port");
            var username = _configuration.GetValue<string>("Smtp:Username");
            var password = _configuration.GetValue<string>("Smtp:Password");

            if (string.IsNullOrWhiteSpace(host)
                || port == 0
                || string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("SMTP configuration is missing or invalid. Verify the 'Smtp' section in appsettings.json.");
            }

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(username));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();
            smtp.Connect(host, port, SecureSocketOptions.StartTls);
            // ensure MailKit doesn't attempt XOAUTH2 when using basic auth/app password
            smtp.AuthenticationMechanisms.Remove("XOAUTH2");
            smtp.Authenticate(username, password);
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}
