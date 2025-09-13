//namespace Education_Platform.Services;


//public static class FileServices
//{
//    public static void MapFileEndpoints(this WebApplication app)
//    {
//        var env = app.Services.GetRequiredService<IWebHostEnvironment>();
//        var rootPath = env.WebRootPath; // بديل عن Directory.GetCurrentDirectory()

//        // Images endpoint
//        app.MapGet("/GetStaticFiles/images/{imageName}", async (string imageName) =>
//            await HandleFileRequest(rootPath, imageName, "images", forceDownload: false));

//        // Files view endpoint
//        app.MapGet("/GetStaticFiles/files/{fileName}", async (string fileName) =>
//            await HandleFileRequest(rootPath, fileName, "files", forceDownload: false));

//        // Videos endpoint view - مع المصادقة
//        app.MapGet("/GetStaticFiles/videos/{videoName}", async (HttpContext context, string videoName) =>
//            await HandleVideoRequestWithAuth(rootPath, context, videoName, "videos"));
//    }

//    private static async Task<IResult> HandleVideoRequestWithAuth(string rootPath, HttpContext context, string videoName, string subfolder)
//    {
//        try
//        {
//            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "")
//                        ?? context.Request.Query["token"].FirstOrDefault();

//            if (string.IsNullOrEmpty(token) || !ValidateToken(token))
//            {
//                return Results.Unauthorized();
//            }

//            var filePath = Path.Combine(rootPath, subfolder, videoName);

//            if (!File.Exists(filePath))
//                return Results.NotFound("الملف غير موجود");

//            var contentType = GetContentType(videoName);

//            return Results.File(filePath, contentType, enableRangeProcessing: true);
//        }
//        catch (Exception ex)
//        {
//            return Results.Problem($"حدث خطأ: {ex.Message}");
//        }
//    }

//    private static async Task<IResult> HandleFileRequest(string rootPath, string fileName, string subfolder, bool forceDownload)
//    {
//        try
//        {
//            var filePath = Path.Combine(rootPath, subfolder, fileName);

//            if (!File.Exists(filePath))
//                return Results.NotFound("الملف غير موجود");

//            var contentType = GetContentType(fileName);

//            return forceDownload
//                ? Results.File(filePath, contentType, fileDownloadName: fileName)
//                : Results.File(filePath, contentType);
//        }
//        catch (Exception ex)
//        {
//            return Results.Problem($"حدث خطأ: {ex.Message}");
//        }
//    }

//    private static string GetContentType(string fileName)
//    {
//        var extension = Path.GetExtension(fileName).ToLowerInvariant();

//        return extension switch
//        {
//            ".jpg" or ".jpeg" => "image/jpeg",
//            ".png" => "image/png",
//            ".gif" => "image/gif",
//            ".pdf" => "application/pdf",
//            ".doc" => "application/msword",
//            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
//            ".xls" => "application/vnd.ms-excel",
//            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//            ".zip" => "application/zip",
//            ".txt" => "text/plain",
//            ".csv" => "text/csv",
//            ".mp4" => "video/mp4",
//            ".webm" => "video/webm",
//            ".avi" => "video/x-msvideo",
//            ".mov" => "video/quicktime",
//            ".mp3" => "audio/mpeg",
//            _ => "application/octet-stream"
//        };
//    }

//    private static bool ValidateToken(string token)
//    {
//        return !string.IsNullOrEmpty(token) && token.Length > 10;
//    }
//}





////public static class FileServices
////{
////    private static readonly string RootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

////    public static void MapFileEndpoints(this WebApplication app)
////    {
////        // Images endpoint
////        app.MapGet("/GetStaticFiles/images/{imageName}", async (string imageName) =>
////            await HandleFileRequest(imageName, "images", forceDownload: false));

////        // Files view endpoint
////        app.MapGet("/GetStaticFiles/files/{fileName}", async (string fileName) =>
////            await HandleFileRequest(fileName, "files", forceDownload: false));

////        // Files download endpoint
////        //app.MapGet("/DownloadStaticFiles/files/{fileName}", async (string fileName) =>
////        //    await HandleFileRequest(fileName, "files", forceDownload: true));

////        // Videos endpoint view - مع المصادقة
////        app.MapGet("/GetStaticFiles/videos/{videoName}", async (HttpContext context, string videoName) =>
////            await HandleVideoRequestWithAuth(context, videoName, "videos"));
////    }

////    private static async Task<IResult> HandleVideoRequestWithAuth(HttpContext context, string videoName, string subfolder)
////    {
////        try
////        {
////            // التحقق من وجود التوكن في header أو query parameter
////            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "")
////                        ?? context.Request.Query["token"].FirstOrDefault();

////            if (string.IsNullOrEmpty(token) || !ValidateToken(token))
////            {
////                return Results.Unauthorized();
////            }

////            var filePath = Path.Combine(RootPath, subfolder, videoName);

////            if (!File.Exists(filePath))
////                return Results.NotFound("الملف غير موجود");

////            var contentType = GetContentType(videoName);

////            // إرجاع الفيديو للعرض فقط بدون تحميل
////            return Results.File(filePath, contentType, enableRangeProcessing: true);
////        }
////        catch (Exception ex)
////        {
////            return Results.Problem($"حدث خطأ: {ex.Message}");
////        }
////    }
////    // Endpoint بدون توكن
////    private static async Task<IResult> HandleVideoRequestWithoutAuth(HttpContext context, string videoName, string subfolder)
////    {
////        try
////        {
////            var filePath = Path.Combine(RootPath, subfolder, videoName);

////            if (!File.Exists(filePath))
////                return Results.NotFound("الملف غير موجود");

////            var contentType = GetContentType(videoName);

////            // إرجاع الفيديو للعرض فقط بدون تحميل
////            return Results.File(filePath, contentType, enableRangeProcessing: true);
////        }
////        catch (Exception ex)
////        {
////            return Results.Problem($"حدث خطأ: {ex.Message}");
////        }
////    }
////    private static async Task<IResult> HandleVideoRequestFast(HttpContext context, string videoName, string subfolder)
////    {
////        var filePath = Path.Combine(RootPath, subfolder, videoName);

////        if (!File.Exists(filePath))
////            return Results.NotFound();

////        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read,
////                                        4096, FileOptions.Asynchronous | FileOptions.SequentialScan);

////        return Results.File(fileStream, GetContentType(videoName), enableRangeProcessing: true);
////    }
////    private static async Task<IResult> HandleFileRequest(string fileName, string subfolder, bool forceDownload)
////    {
////        try
////        {
////            var filePath = Path.Combine(RootPath, subfolder, fileName);

////            if (!File.Exists(filePath))
////                return Results.NotFound("الملف غير موجود");

////            var contentType = GetContentType(fileName);

////            return forceDownload
////                ? Results.File(filePath, contentType, fileDownloadName: fileName)
////                : Results.File(filePath, contentType);
////        }
////        catch (Exception ex)
////        {
////            return Results.Problem($"حدث خطأ: {ex.Message}");
////        }
////    }

////    private static string GetContentType(string fileName)
////    {
////        var extension = Path.GetExtension(fileName).ToLowerInvariant();

////        return extension switch
////        {
////            ".jpg" or ".jpeg" => "image/jpeg",
////            ".png" => "image/png",
////            ".gif" => "image/gif",
////            ".pdf" => "application/pdf",
////            ".doc" => "application/msword",
////            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
////            ".xls" => "application/vnd.ms-excel",
////            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
////            ".zip" => "application/zip",
////            ".txt" => "text/plain",
////            ".csv" => "text/csv",
////            ".mp4" => "video/mp4",
////            ".webm" => "video/webm",
////            ".avi" => "video/x-msvideo",
////            ".mov" => "video/quicktime",
////            ".mp3" => "audio/mpeg",
////            _ => "application/octet-stream"
////        };
////    }

////    // دالة للتحقق من صحة التوكن
////    private static bool ValidateToken(string token)
////    {
////        // هنا يجب تنفيذ منطق التحقق من صحة التوكن
////        // يمكن استخدام JWT validation أو التحقق من قاعدة البيانات

////        // مثال بسيط (يجب استبداله بمنطق التحقق الفعلي)
////        return !string.IsNullOrEmpty(token) && token.Length > 10;

////        // في التطبيق الحقيقي، يمكن استخدام:
////        // - JWT validation
////        // - التحقق من قاعدة البيانات
////        // - التحقق من صلاحية التوكن
////    }

////    // Example authorization method (implement your logic)
////    private static bool UserCanAccessFile(string fileName)
////    {
////        // Your authorization logic here
////        return true;
////    }
////}