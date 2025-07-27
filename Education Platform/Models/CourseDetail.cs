using System.Diagnostics.Tracing;

namespace Education_Platform.Models;

public class CourseDetail
{
    public int CourseId { get; set; }
    public int Lecture { get; set; }
    public string? Video { get; set; }
    public string? Summary { get; set; }

    public string? sourceId { get; set; }

    public string? UploadedFilePath { get; set; }


    public Course Course { get; set; }
}





