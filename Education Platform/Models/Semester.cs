namespace Education_Platform.Models;

public class Semester
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; }

    public ICollection<Course> Courses { get; set; } = [];
    public ICollection<TeacherSemester> TeacherSemesters { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
    public ICollection<AcademicSchedule> AcademicSchedules { get; set; } = [];
}
