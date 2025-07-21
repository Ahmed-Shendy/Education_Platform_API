namespace Education_Platform.Models;

public class AcademicYearCourse
{
    public int AcademicYearId { get; set; }
    public int CourseId { get; set; }

    public AcademicYear AcademicYear { get; set; }
    public Course Course { get; set; }
}