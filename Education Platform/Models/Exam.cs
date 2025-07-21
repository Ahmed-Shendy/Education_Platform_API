using System.ComponentModel.DataAnnotations.Schema;

namespace Education_Platform.Models;

public class Exam
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Type { get; set; } // Final or anther
    public double Max_Grade { get; set; }  // 100
    public double Min_Grade { get; set; }  // 50 to success
    [Column(TypeName = "time(0)")]
    public TimeOnly StartTime { get; set; }
    [Column(TypeName = "time(0)")]
    public TimeOnly EndTime { get; set; }
    [Column(TypeName = "time(0)")]
    public TimeSpan? Duration { get; set; }
    public string Content { get; set; }
    public DateOnly Date { get; set; } // Date of the exam
    public int StageId { get; set; }
    public int AcademicYearId { get; set; }
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public int StudyLevelId { get; set; }

    public Stage Stage { get; set; }
    public AcademicYear AcademicYear { get; set; }
    public Course Course { get; set; }
    public Semester Semester { get; set; }
    public StudyLevel StudyLevel { get; set; }

    public ICollection<StudentExam> StudentExams { get; set; } = [];
    public ICollection<TeacherExam> TeacherExams { get; set; } = [];
}

