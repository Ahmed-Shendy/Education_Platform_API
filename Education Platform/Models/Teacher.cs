namespace Education_Platform.Models;

public class Teacher
{
    public int Id { get; set; } // FK to ApplicationUser
    public string Name { get; set; }
    public DateOnly  BirthDate { get; set; }
    public string SSN { get; set; } // Social Security Number
    public string Address { get; set; }
    public string Photo { get; set; }
    public string Gender { get; set; }
    public string Status { get; set; }
    public string BirthCertificate { get; set; }
    public string CV { get; set; }
    public string Employer { get; set; }

    // Navigation properties
    public string? UserId { get; set; }
    public User? User { get; set; }
    public int? StageId { get; set; }
    public Stage? Stage { get; set; }
    public int? RoleId { get; set; }
    public Roles? Role { get; set; }

    public Discount_Code? discount_Code { get; set; } // Navigation property to the discount code created by the teacher
    public ICollection<TeacherExam> TeacherExams { get; set; } = new List<TeacherExam>();
    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = new List<ScheduleTeacherCourse>();
    public ICollection<TeacherStudyLevel> TeacherStudyLevels { get; set; } = new List<TeacherStudyLevel>();
    public ICollection<TeacherSemester> TeacherSemesters { get; set; } = new List<TeacherSemester>();
    public ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public ICollection<TeacherPhone> TeacherPhones { get; set; } = new List<TeacherPhone>();
    public ICollection<StudentAndTeacher> StudentTeachers { get; set; } = new List<StudentAndTeacher>();
}




