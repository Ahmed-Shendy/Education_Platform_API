namespace Education_Platform.Models;

public class AcademicYear
{
    public int Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<AcademicYearSemester> academicYearSemesters { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
    public ICollection<AcademicYearCourse> AcademicYearCourses { get; set; } = [];
}

public class AcademicYearSemester
{
    public Semester Semester { get; set; } = null!; // Navigation property to Semester
    public int SemesterId { get; set; } // Foreign key to Semester

    public int academicYearId { get; set; } // Foreign key to AcademicSchedule
    public AcademicYear academicYear { get; set; } = null!; // Navigation property to AcademicSchedule

}



