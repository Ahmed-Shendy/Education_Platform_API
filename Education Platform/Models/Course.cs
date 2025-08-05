namespace Education_Platform.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? StageId { get; set; }
    public int? SemesterId { get; set; }
    public int? StudyLevelId { get; set; }

    public int? PlanId { get; set; }

    // Navigation properties

    public Plan? Plan { get; set; }
    public Stage? Stage { get; set; }
    public Semester? Semester { get; set; }
    public StudyLevel? StudyLevel { get; set; }
    public ICollection<AcademicYearCourse> AcademicYearCourses { get; set; } = new List<AcademicYearCourse>();
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    public ICollection<CourseDetail> CourseDetails { get; set; } = new List<CourseDetail>();
    public ICollection<CourseCartoon_video> courseCartoon_Videos { get; set; } = [];

    public ICollection<Exam> Exams { get; set; }  = new List<Exam>();
    public ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = new List<ScheduleTeacherCourse>();
}






