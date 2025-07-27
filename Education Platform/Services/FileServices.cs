namespace Education_Platform.Services;

public static class FileServices
{
    private static readonly string RootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

    public static void MapFileEndpoints(this WebApplication app)
    {
        // Images endpoint
        app.MapGet("/GetStaticFiles/images/{imageName}", async (string imageName) =>
            await HandleFileRequest(imageName, "images", forceDownload: false));

        // Files view endpoint
        app.MapGet("/GetStaticFiles/files/{fileName}", async (string fileName) =>
            await HandleFileRequest(fileName, "files", forceDownload: false));

        // Files download endpoint
        app.MapGet("/DownloadStaticFiles/files/{fileName}", async (string fileName) =>
            await HandleFileRequest(fileName, "files", forceDownload: true));
    }

    private static async Task<IResult> HandleFileRequest(string fileName, string subfolder, bool forceDownload)
    {
        try
        {
            var filePath = Path.Combine(RootPath, subfolder, fileName);

            if (!File.Exists(filePath))
                return Results.NotFound("الملف غير موجود");

            // Add any authorization checks here
            // if (!UserCanAccessFile(fileName)) return Results.Forbid();

            var contentType = GetContentType(fileName);

            return forceDownload
                ? Results.File(filePath, contentType, fileDownloadName: fileName)
                : Results.File(filePath, contentType);
        }
        catch (Exception ex)
        {
            return Results.Problem($"حدث خطأ: {ex.Message}");
        }
    }

    private static string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".zip" => "application/zip",
            ".txt" => "text/plain",
            ".csv" => "text/csv",
            ".mp4" => "video/mp4",
            ".mp3" => "audio/mpeg",
            _ => "application/octet-stream"
        };
    }

    // Example authorization method (implement your logic)
    private static bool UserCanAccessFile(string fileName)
    {
        // Your authorization logic here
        return true;
    }
}