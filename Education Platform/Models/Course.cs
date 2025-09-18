namespace Education_Platform.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int? StageId { get; set; }
    public int SemesterId { get; set; }
    public int StudyLevelId { get; set; }
    public int AcademicYearId { get; set; }

    [Precision(18, 2)]
    public decimal  Price { get; set; }
    [Precision(5, 2)]
    public decimal  DiscountPercentage { get; set; } = 0;

    [Precision(18, 2)]
    public decimal OfflinePrice { get; set; }
    [Precision(5, 2)]
    public decimal OfflineDiscountPercentage { get; set; } = 0;



    public Stage? Stage { get; set; }
    public Semester Semester { get; set; }
    public StudyLevel StudyLevel { get; set; }
    public AcademicYear AcademicYear { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public ICollection<CoursesPlan> CoursesPlans { get; set; } = new List<CoursesPlan>();
    public ICollection<CourseDetail> CourseDetails { get; set; } = new List<CourseDetail>();

  //  public ICollection<CourseCartoon_video> courseCartoon_Videos { get; set; } = [];

    public ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = new List<ScheduleTeacherCourse>();
}



