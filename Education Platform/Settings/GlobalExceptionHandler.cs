using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Education_Platform.Settings;



public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IServiceProvider _serviceProvider;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
       // _logger.LogError(exception, "Something went wrong: {Message}", exception.Message);

        // تجميع بيانات إضافية إضافية لتسجيلها
        var customAdditionalData = new
        {
            TraceIdentifier = httpContext.TraceIdentifier,
            Timestamp = DateTime.UtcNow,
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
            MachineName = Environment.MachineName
        };

        // إنشاء scope مؤقت لاستخدام IErrorLogService
        using (var scope = _serviceProvider.CreateScope())
        {
            var errorLogService = scope.ServiceProvider.GetRequiredService<IErrorLogService>();

            // تمرير customAdditionalData كـ JSON string
            await errorLogService.LogErrorAsync(
                exception,
                httpContext,
                JsonSerializer.Serialize(customAdditionalData));
        }

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Something went wrong. Please try again later.",
            Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
            Detail = "An unexpected error occurred. Please try again later."
        };

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken: cancellationToken);

        return true;
    }
}


//public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger 
//                                    , IErrorLogService errorLogService
//                ) : IExceptionHandler
//{
//    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

//    private readonly IErrorLogService _errorLogService = errorLogService;



//    public async ValueTask<bool> TryHandleAsync(
//      HttpContext httpContext,
//      Exception exception,
//      CancellationToken cancellationToken)
//    {
//        // تسجيل الخطأ في السجل
//        _logger.LogError(exception, "Something went wrong: {Message}", exception.Message);

//        // تسجيل الخطأ في قاعدة البيانات
//        await _errorLogService.LogErrorAsync(exception, httpContext);

//        // إنشاء استجابة الخطأ
//        var problemDetails = new ProblemDetails
//        {
//            Status = StatusCodes.Status500InternalServerError,
//            Title = "Internal Server Error",
//            Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
//            Detail = "An unexpected error occurred. Please try again later."
//        };

//        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

//        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken: cancellationToken);

//        return true;
//    }
//    //public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
//    //{
//    //    _logger.LogError(exception, "Something went wrong: {Message}", exception.Message);

//    //    var problemDetails = new ProblemDetails
//    //    {
//    //        Status = StatusCodes.Status500InternalServerError,
//    //        Title = "Internal Server Error",
//    //        Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"
//    //    };

//    //    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

//    //    await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken: cancellationToken);

//    //    return true;
//    //}
//}