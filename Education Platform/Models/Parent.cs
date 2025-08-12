using Education_Platform.Entity.Student;
using System.Data;

namespace Education_Platform.Models;

public class Parent
{
    public int Id { get; set; }
    
    public bool IsJobDiscountAccepted { get; set; } = false;
    public string? ProofEmployment { get; set; }

    public string UserId { get; set; }
    public User User { get; set; }

    public int? RoleId { get; set; }
    public Roles? Role { get; set; }

    public int? Job_DiscountId { get; set; }
    public Job_Discount? Job_Discount { get; set; }

    public ICollection<ParentPhone>? Phones { get; set; } = new List<ParentPhone>();
    public ICollection<ParentJob>? Jobs { get; set; } = new List<ParentJob>();
    public ICollection<Student>? Students { get; set; } = [];
}

public class ParentProfile
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string SSN { get; set; } // Social Security Number
    public string? Country { get; set; }
    public string? Governorate { get; set; }

    public decimal? Discount { get; set; }
    public string? Job { get; set; } 
    public int? Mex_Students { get; set; } 

    public int Students_Count { get; set; } = 0;

    public List<string> Phones { get; set; } = [];

    public ICollection<ParentJobProfile>? Jobs { get; set; } = [];
    public List<StudentApplication> Children { get; set; } = [] ;

    public ICollection<AllJob_Discount>? allJob_Discount { get; set; } = []; // For the current job discount

}
public class ParentJobProfile
{
    public string Job { get; set; }
    public string Gender { get; set; }
}


public class AllJob_Discount
{
   // public int id { get; set; }
    public string Job { get; set; } = string.Empty;
    public decimal Discount { get; set; } = 0.0m;
    public int Mex_Students { get; set; }
}


