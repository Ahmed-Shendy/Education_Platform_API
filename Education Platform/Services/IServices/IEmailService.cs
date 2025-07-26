namespace Education_Platform.Services.IServices;

public interface IEmailService
{
    Task SendEmailAsync(string email, string subject, string message);

}
