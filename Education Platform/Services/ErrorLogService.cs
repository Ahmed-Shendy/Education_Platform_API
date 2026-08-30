using Education_Platform.Models.DbContext;
using Education_Platform.Services.IServices;

namespace Education_Platform.Services;

public class ErrorLogService : IErrorLogService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ErrorLogService> _logger;

    public ErrorLogService(IServiceProvider serviceProvider, ILogger<ErrorLogService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task LogErrorAsync(Exception exception, HttpContext context = null, string customAdditionalData = null)
    {
        try
        {
            // إنشاء scope جديد لكل عملية تسجيل
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var errorLog = new ErrorLog
                {
                    Message = exception.Message,
                    StackTrace = exception.StackTrace,
                    Source = exception.Source,
                    ExceptionType = exception.GetType().Name,
                    OccurredAt = DateTime.UtcNow
                };

                if (context != null)
                {
                    errorLog.RequestPath = context.Request.Path;
                    errorLog.RequestMethod = context.Request.Method;
                    errorLog.UserEmail = context.User?.Identity?.Name;
                    errorLog.UserIp = context.Connection.RemoteIpAddress?.ToString();

                    if (context.Response != null)
                    {
                        errorLog.StatusCode = context.Response.StatusCode;
                    }

                    // تجميع بيانات إضافية تلقائياً من الـ HttpContext
                    var autoAdditionalData = new
                    {
                        QueryString = context.Request.QueryString.Value,
                        Headers = context.Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                        Cookies = context.Request.Cookies.ToDictionary(c => c.Key, c => c.Value),
                        UserAgent = context.Request.Headers["User-Agent"].ToString(),
                        IsAuthenticated = context.User?.Identity?.IsAuthenticated
                    };

                    errorLog.AdditionalData = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        AutoCollected = autoAdditionalData,
                        Custom = customAdditionalData
                    });
                }
                else
                {
                    errorLog.AdditionalData = customAdditionalData;
                }

                dbContext.ErrorLogs.Add(errorLog);
                await dbContext.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
           // _logger.LogError(ex, "Failed to save error to database: {Message}", ex.Message);
        }
    }
}