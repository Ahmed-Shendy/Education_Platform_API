namespace Education_Platform.Models;

public class Teacher
{
    public int Id { get; set; } // FK to ApplicationUser
   

    public bool IsDeleted { get; set; } = false; // Soft delete flag
    public DateTime? DeleteTime { get; set; } // Timestamp of deletion
    public string Status { get; set; }
    public string BirthCertificate { get; set; }
    public string CV { get; set; }
    public string Employer { get; set; }

    // Navigation properties
    public string UserId { get; set; }
    public User User { get; set; }
    //public int? StageId { get; set; }
   // public Stage? Stage { get; set; }


    public Discount_Code? discount_Code { get; set; } // Navigation property to the discount code created by the teacher
    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = new List<ScheduleTeacherCourse>();
    public ICollection<TeacherStudyLevel> TeacherStudyLevels { get; set; } = new List<TeacherStudyLevel>();
    public ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public ICollection<TeacherPhone> TeacherPhones { get; set; } = new List<TeacherPhone>();
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

}




