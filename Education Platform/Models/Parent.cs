using System.Data;

namespace Education_Platform.Models;

public class Parent
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string SSN { get; set; } 
    public string Address { get; set; } 

    public string? UserId { get; set; }
    public User? User { get; set; }

    public int? RoleId { get; set; }
    public Roles? Role { get; set; }

    public int? Job_DiscountId { get; set; }
    public Job_Discount? Job_Discount { get; set; }

    public ICollection<ParentPhone>? Phones { get; set; } = new List<ParentPhone>();
    public ICollection<ParentJob>? Jobs { get; set; } = new List<ParentJob>();
    public ICollection<Student>? Students { get; set; } = [];
}
