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
    public string CourseName { get; set; }

    public string TeacherName { get; set; }
    public int CourseId { get; set; }
    public int Lecture { get; set; }
    public string? SummaryFile { get; set; } = null;

}
