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

    public int? Job_DiscountId { get; set; }
    public Job_Discount? Job_Discount { get; set; }

    public int? Job_DiscountIdApply { get; set; }
    public string? Job_DiscountNameApply { get; set; }

    public string? WhatsApp_number { get; set; } 

    public ICollection<ParentPhone>? Phones { get; set; } = new List<ParentPhone>();
    public ICollection<ParentJob>? Jobs { get; set; } = new List<ParentJob>();
    public ICollection<Student>? Students { get; set; } = [];

    public ICollection<StudentApply>? StudentApplies { get; set; } = new List<StudentApply>();
}
