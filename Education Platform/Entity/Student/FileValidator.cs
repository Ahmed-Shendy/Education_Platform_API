using FluentValidation.Results;
using ValidationResult = FluentValidation.Results.ValidationResult;
namespace Education_Platform.Entity.Student;

public class FileValidator : IFileValidator
{
    private readonly IConfiguration _configuration;

    public FileValidator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<ValidationResult> ValidateAsync(IFormFile file)
    {
        var result = new ValidationResult();
        var fileSettings = _configuration.GetSection("FileSettings");

        // التحقق من حجم الملف
        var maxSize = fileSettings["MaxFileSizeInMB"] ?? "50";
        var maxSizeBytes = long.Parse(maxSize) * 1024 * 1024;

        if (file.Length > maxSizeBytes)
        {
            result.Errors.Add(new ValidationFailure("File",
                $"حجم الملف يتجاوز الحد المسموح به ({maxSize}MB)"));
        }

        // التحقق من امتداد الملف
        var extension = Path.GetExtension(file.FileName).ToLower();
        var allowedImages = fileSettings.GetSection("AllowedImagesExtensions").Get<string[]>();
        var allowedDocs = fileSettings.GetSection("AllowedDocumentExtensions").Get<string[]>();

        if (allowedImages == null || allowedDocs == null)
        {
            result.Errors.Add(new ValidationFailure("File",
                "إعدادات أنواع الملفات غير صحيحة"));
            return result;
        }

        if (!allowedImages.Contains(extension) && !allowedDocs.Contains(extension))
        {
            result.Errors.Add(new ValidationFailure("File",
                $"امتداد الملف '{extension}' غير مسموح به"));
        }

        return result;
    }
}
public interface IFileValidator
{
    Task<ValidationResult> ValidateAsync(IFormFile file);
}