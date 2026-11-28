using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace WebApi.Practice.Services
{
    public class GmailEmailService : BaseEmailService
    {
        private readonly IConfiguration _configuration;

        public GmailEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task SendAsync(
            string to,
            string subject,
            string formattedBody)
        {
            var email = _configuration["GmailSettings:Email"];
            var password = _configuration["GmailSettings:AppPassword"];
            var host = _configuration["GmailSettings:Host"];
            var port = _configuration.GetValue<int>("GmailSettings:Port");

            Console.WriteLine($"Email configured: {!string.IsNullOrWhiteSpace(email)}");

            Console.WriteLine( $"Password configured: {!string.IsNullOrWhiteSpace(password)}");

            Console.WriteLine($"Host configured: {!string.IsNullOrWhiteSpace(host)}");

            Console.WriteLine($"Port configured: {port}");

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(host) ||
                port <= 0)
            {
                throw new InvalidOperationException(
                    "Gmail SMTP configuration is incomplete.");
            }

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress("My Web API", email));

            message.To.Add(
                MailboxAddress.Parse(to));

            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = formattedBody
            };

            using var smtpClient = new SmtpClient();

            await smtpClient.ConnectAsync(
                host,
                port,
                SecureSocketOptions.StartTls);

            await smtpClient.AuthenticateAsync(
                email,
                password);

            await smtpClient.SendAsync(message);

            await smtpClient.DisconnectAsync(true);
        }
    }
}