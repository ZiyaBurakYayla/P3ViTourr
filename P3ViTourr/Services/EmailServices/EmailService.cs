using MailKit.Net.Smtp;
using MimeKit;
using System.Net.Mail;

namespace P3ViTourr.Services.EmailServices
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string receiverEmail, string subject, string message)
        {
            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress("ViTour Rezervasyon", "mail_adresiniz@gmail.com"));
            mimeMessage.To.Add(new MailboxAddress("Sayın Katılımcı", receiverEmail));
            mimeMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = message;
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, false);
                await client.AuthenticateAsync("ziyayayla75@gmail.com", "yrze zcph vbgq ikwg");
                await client.SendAsync(mimeMessage);
                await client.DisconnectAsync(true);
            }
        }
    }
}