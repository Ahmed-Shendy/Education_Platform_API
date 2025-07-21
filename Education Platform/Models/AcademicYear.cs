namespace Education_Platform.Models;

public class AcademicYear
{
    public int Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<Semester> Semesters { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
    public ICollection<AcademicYearCourse> AcademicYearCourses { get; set; } = [];
}




