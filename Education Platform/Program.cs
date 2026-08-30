
using Education_Platform.Settings;
using Hangfire;
using HangfireBasicAuthenticationFilter;


namespace Education_Platform
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            }); 

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Add other services (Dependencies, DbContext, etc.)
            builder.Services.AddDependencies(builder.Configuration);

           

            builder.Services.AddSession();

            var app = builder.Build();


            // 1. Global Exception Handler
            app.UseExceptionHandler();

            app.UseHttpsRedirection(); // to redirect HTTP requests to HTTPS only

            // 2. Security Headers
            app.Use(async (context, next) =>
            {
                context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";

                await next();
            });

            // 3. HTTPS
            app.UseHttpsRedirection();

            // 4. Static Files
            app.UseStaticFiles(); // يخدم wwwroot/images/ مباشرة
            //app.MapFileEndpoints();

            // 5. Routing
            app.UseRouting();

            // 6. CORS
            app.UseCors("AllowLocalhost");

            // 7. Session 
            app.UseSession();

            // 8. Authentication
            app.UseAuthentication();

            // 9. Authorization
            app.UseAuthorization();

            // 10. Swagger
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Education Platform API v1");
                c.RoutePrefix = "swagger";
            });

            // 11. Hangfire Dashboard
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

            // 12. Controllers
            app.MapControllers();

            // 13. SPA Fallback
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

