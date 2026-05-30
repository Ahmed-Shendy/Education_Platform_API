
using Education_Platform.Services;
using Education_Platform.Settings;
using Hangfire;
using HangfireBasicAuthenticationFilter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.FileProviders;
using OfficeOpenXml;

namespace Education_Platform
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Add other services (Dependencies, DbContext, etc.)
            builder.Services.AddDependencies(builder.Configuration);

           

            builder.Services.AddSession();

            var app = builder.Build();

            // 🔹 1. Security Headers - الأول
            app.Use(async (context, next) =>
            {
                context.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
                context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
                context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
                await next();
            });

            // 🔹 2. HTTPS Redirection
            app.UseHttpsRedirection();

            
            app.UseStaticFiles(); // يخدم wwwroot/images/ مباشرة

            // 🔹 4. CORS
            app.UseCors("AllowLocalhost");

            // 🔹 5. Authentication & Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // 🔹 6. Session
            app.UseSession();

            // 🔹 7. Exception Handling
            app.UseExceptionHandler();

            // 🔹 8. Swagger
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Education Platform API v1");
                c.RoutePrefix = "swagger";
            });

            // 🔹 9. Hangfire Dashboard
            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
                Authorization =
                [
                    new HangfireCustomBasicAuthenticationFilter
                    {
                        User = app.Configuration.GetValue<string>("HangfireSettings:Username"),
                        Pass = app.Configuration.GetValue<string>("HangfireSettings:Password")
                    }
                ],
                DashboardTitle = "Education Platform Dashboard"
            });

            
            //app.MapFileEndpoints();

            // 🔹 11. API Controllers
            app.MapControllers();

            // 🔹 12. Fallback to React 
            app.MapFallbackToFile("index.html");


            // call the background job immediately on startup
            // 🔹 13. Background Job - Cleanup Expired Refresh Tokens every 3 days
            RecurringJob.AddOrUpdate<BackgroundJobServiceBase>(
               "Background-Job-Service-Base",
               service => service.CleanupExpiredRefreshTokens(),
               "0 3 */3 * *");


            // 🔹 13. Database Initialization
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();
            }

            app.Run();

        }
    }
}
