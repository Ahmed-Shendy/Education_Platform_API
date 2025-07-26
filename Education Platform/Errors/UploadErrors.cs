namespace Education_Platform.Errors;

//add UploadErrors
public class UploadErrors
{
    public static readonly Error FileUploadError =
        new("upload.FileUploadError", "File upload failed", StatusCodes.Status500InternalServerError);
    public static readonly Error FileNotFoundError =
        new("upload.FileNotFoundError", "File not found", StatusCodes.Status404NotFound);
    public static readonly Error InvalidFileTypeError =
        new("upload.InvalidFileTypeError", "Invalid file type", StatusCodes.Status400BadRequest);
    public static readonly Error FileSizeExceededError =
        new("upload.FileSizeExceededError", "File size exceeds the allowed limit", StatusCodes.Status400BadRequest);
}
