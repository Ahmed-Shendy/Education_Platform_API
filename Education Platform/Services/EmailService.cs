
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;
using Education_Platform.Services.IServices;
using Education_Platform.Settings;
namespace Education_Platform.Services;

public class EmailService : IEmailService
{
    private readonly IOptions<EmailSettings> _options;

    public EmailService(IOptions<EmailSettings> options)
    {
        _options = options;
    }

    public async Task SendEmailAsync(string email, string subject, string message)
    {
        var settings = _options.Value;
        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress("Education Platform", settings.From));
        emailMessage.To.Add(new MailboxAddress("", email));
        emailMessage.Subject = subject;
        emailMessage.Body = new TextPart("plain") { Text = message };

        using var client = new SmtpClient();
        await client.ConnectAsync(settings.SmtpServer,
                                 settings.Port,
                                 SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(settings.Username,
                                     settings.Password);
        await client.SendAsync(emailMessage);
        await client.DisconnectAsync(true);
    }
}
