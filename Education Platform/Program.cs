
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


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.UseExceptionHandler(); // Ensure you have an error handling endpoint configured
            app.UseStaticFiles();
            //app.MapStaticAssets();


            app.MapControllers();

            app.Run();
        }
    }
}
