namespace Education_Platform.Entity.Courses;

// display Course
public class displayCourseDetail
{
    public string CourseName { get; set; }
    public int Lecture { get; set; }
    public string? SummaryFile { get; set; }

}

public class Display_CourseLecture
{
    public int Id { get; set; } // Assuming Id is the primary key for CourseDetail
    public int CourseId { get; set; }
    public string CourseName { get; set; }
  //  public string? TeacherName { get; set; }
    public int Lecture { get; set; }
    public string? LectureVideo { get; set; } = null;

    public string? LectureCartonVideo { get; set; } = null;
    public string? SummaryFile { get; set; } = null;
    public string? CartonVideoSummaryFile { get; set; }


    //public List<Display_CourseLectureDetail> Lectures { get; set; } = new List<Display_CourseLectureDetail>();


}

public class Display_OfflineCourseLecture
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
    public string? TeacherName { get; set; }
    public List<Display_CourseLectureDetail> Lectures { get; set; } = new List<Display_CourseLectureDetail>();

}
public class Display_CourseLectureDetail
{
    public int Id { get; set; } // Assuming Id is the primary key for CourseDetail
    public int Lecture { get; set; }
    public string? SummaryFile { get; set; } = null;

}

