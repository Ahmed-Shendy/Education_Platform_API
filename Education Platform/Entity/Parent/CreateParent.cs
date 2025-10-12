using Education_Platform.Entity.Student;
using Education_Platform.Entity.Teacher;
using Education_Platform.Settings;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Parent;

public class CreateParent
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }

    //[Required]
    //public string SSN { get; set; }

    //[Required]
    //public string Country { get; set; }
    //[Required]
    //public string Governorate { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
    [Required]
    public string WhatsApp_number { get; set; }

    public List<string> AllPhones { get; set; } = [];
    public List<ParentJobDto>? Jobs { get; set; } = [];
}


public class ParentProfile
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public DateOnly? BirthDate { get; set; }
    //public string SSN { get; set; } // Social Security Number
    //public string? Country { get; set; }
    //public string? Governorate { get; set; }
    public string WhatsApp_number { get; set; }

    //public decimal? Discount { get; set; }
    //public string? Job { get; set; }
    //public int? Mex_Students { get; set; }

    public int Students_Count { get; set; } = 0;

    public List<string> Phones { get; set; } = [];

    public ICollection<ParentJobProfile>? Jobs { get; set; } = [];
    public List<StudentApplication> Children { get; set; } = [];

  //  public ICollection<AllJob_Discount>? allJob_Discount { get; set; } = []; // For the current job discount

}
public class ParentJobProfile
{
    public string Job { get; set; }
    public string Gender { get; set; }
}


public class AllJob_Discount
{
    public int id { get; set; }
    public string Job { get; set; } = string.Empty;
    public decimal Discount { get; set; } = 0.0m;
    public int Mex_Students { get; set; }
}




public class StudentApplyDTO
{

    public string studentName { get; set; }
    public int studentId { get; set; }
    public int planId { get; set; }

    public int? scheduleTimeId { get; set; }
    public string planName { get; set; }
    public string? scheduleTimeName { get; set; }
    public int ParentId { get; set; }
    public string StudyLevelName { get; set; }
    public decimal TotlePrice { get; set; }

    public ICollection<StudentApplyCourseDTO>? Courses { get; set; } = new List<StudentApplyCourseDTO>();

}

public class StudentApplyCourseDTO
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }

}