using System.Diagnostics.Tracing;

namespace Education_Platform.Models;

public class CourseDetail
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int Lecture { get; set; }
   // public int? School_ClassId { get; set; }
    public string? Video { get; set; }

    public string? CartonVideo { get; set; }


    public string? Summary { get; set; }
    public string? sourceId { get; set; }

    public string? UploadedFilePath { get; set; }

    public string? CartonVideoSummary { get; set; }



    // public School_Class School_Class { get; set; }

    public Course Course { get; set; }
}





