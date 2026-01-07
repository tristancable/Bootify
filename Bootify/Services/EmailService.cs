using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.IO;
using System.Text.Json;

namespace Bootify.Services
{
    public class EmailService
    {
        private readonly string _email;
        private readonly string _password;

        public EmailService()
        {
            var secrets = LoadSecrets();
            _email = secrets.SmtpEmail;
            _password = secrets.SmtpAppPassword;
        }

        public void Send(IEnumerable<string> recipients, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_email));

            foreach (var email in recipients)
                message.To.Add(MailboxAddress.Parse(email));

            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();
            client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            client.Authenticate(_email, _password);
            client.Send(message);
            client.Disconnect(true);
        }

        private static Secrets LoadSecrets()
        {
            var json = File.ReadAllText("secrets.json");
            return JsonSerializer.Deserialize<Secrets>(json)!;
        }

        private class Secrets
        {
            public string SmtpEmail { get; set; } = "";
            public string SmtpAppPassword { get; set; } = "";
        }
    }
}