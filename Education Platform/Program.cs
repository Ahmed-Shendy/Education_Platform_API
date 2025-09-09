
using Education_Platform.Services;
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

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}
            // Enable Swagger in all environments
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Education Platform API v1");
                c.RoutePrefix = "swagger";
            });

            app.UseHttpsRedirection();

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
                DashboardTitle = "Education Platform Dashboard",
                //IsReadOnlyFunc = (DashboardContext conext) => true
            });

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.UseCors("AllowLocalhost"); // Ensure CORS is configured in your services
            app.UseExceptionHandler(); // Ensure you have an error handling endpoint configured
            app.UseSession();

            // app.UseStaticFiles(); // For the wwwroot folder

            app.Use(async (context, next) =>
            {
                context.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
                context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
                context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
                await next();
            });
            app.MapControllers();
            app.MapFileEndpoints();

            // تهيئة قاعدة البيانات 
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();
            }


            app.Run();
            ////// Endpoint لتحميل الصور
            ////app.MapGet("/GetStaticFiles/images/{imageName}", async (string imageName) =>
            ////{
            ////    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", imageName);

            ////    if (!System.IO.File.Exists(imagePath))
            ////        return Results.NotFound("الصورة غير موجودة");

            ////    // يمكنك إضافة تحقق من الصلاحيات هنا
            ////    // if (!UserCanAccessImage(imageName)) return Results.Forbid();


            ////    // تحديد نوع الملف تلقائياً
            ////    var contentType = GetContentType(imageName);
            ////    return Results.File(imagePath, contentType);
            ////});

            ////// Endpoint لـعرض الملفات (بدون تحميل)
            ////app.MapGet("/GetStaticFiles/files/{fileName}", async (string fileName) =>
            ////{
            ////    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", fileName);

            ////    if (!System.IO.File.Exists(filePath))
            ////        return Results.NotFound("الملف غير موجود");

            ////    // تحديد نوع المحتوى تلقائياً
            ////    var contentType = GetContentType(fileName);

            ////    // إرجاع الملف للعرض في المتصفح (بدون إجبار التحميل)
            ////    return Results.File(filePath, contentType);
            ////});
            ////// Endpoint لتحميل الملفات
            ////app.MapGet("/DownloadStaticFiles/files/{fileName}", async (string fileName) =>
            ////{
            ////    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", fileName);

            ////    if (!System.IO.File.Exists(filePath))
            ////        return Results.NotFound("الملف غير موجود");

            ////    // يمكنك إضافة تحقق من الصلاحيات هنا
            ////    // if (!UserCanAccessFile(fileName)) return Results.Forbid();

            ////    // تحديد نوع الملف تلقائياً مع إجبار التحميل
            ////    var contentType = GetContentType(fileName);
            ////    return Results.File(filePath, contentType, fileDownloadName: fileName);
            ////});

            ////// دالة مساعدة لتحديد نوع المحتوى
            ////string GetContentType(string fileName)
            ////{
            ////    var extension = Path.GetExtension(fileName).ToLowerInvariant();
            ////    return extension switch
            ////    {
            ////        ".jpg" or ".jpeg" => "image/jpeg",
            ////        ".png" => "image/png",
            ////        ".gif" => "image/gif",
            ////        ".pdf" => "application/pdf",
            ////        ".doc" => "application/msword",
            ////        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ////        ".xls" => "application/vnd.ms-excel",
            ////        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ////        ".zip" => "application/zip",
            ////        _ => "application/octet-stream" // نوع افتراضي
            ////    };
            ////}


        }
    }
}
