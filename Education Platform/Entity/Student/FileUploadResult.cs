namespace Education_Platform.Entity.Student;

public class FileUploadResult
{
    public int SuccessCount { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
    public List<UploadedFileInfo> UploadedFiles { get; set; } = new List<UploadedFileInfo>();
}
