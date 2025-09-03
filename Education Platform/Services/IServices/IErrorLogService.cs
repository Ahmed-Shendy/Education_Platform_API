namespace Education_Platform.Services.IServices;

public interface IErrorLogService
{
    Task LogErrorAsync(Exception exception, HttpContext context = null, string customAdditionalData = null);
}