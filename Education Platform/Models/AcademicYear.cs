namespace Education_Platform.Models;

public class AcademicYear
{
    public int Id { get; set; }

    public bool IsCurrent { get; set; } = false; // Indicates if this is the current academic year
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<AcademicYearSemester> academicYearSemesters { get; set; } = [];
    public ICollection<AcademicSchedule> AcademicSchedules { get; set; } = [];

    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Course> courses { get; set; } = new List<Course>();

}



