namespace Education_Platform.Models;

public class Discount_Code
{
    public int Id { get; set; }
    public string Code { get; set; }
    [Precision(8, 2)]

    public decimal Discount { get; set; } = 0.0m;
    public DateTime? ExpirationDate { get; set; } //= DateTime.UtcNow.AddYears(1); // Default to one year from now
    public bool IsActive { get; set; } = true; // Indicates if the discount code is currently active
    [Precision(8, 2)]

    public decimal Profit_Percentage { get; set; } = 0.0m; // Percentage of profit from the discount code
    [Precision(8, 2)]

    public decimal total_Profit { get; set; } = 0.0m; // Total profit generated from this discount code

    public int? Max_Uses { get; set; } = 0; // Maximum number of times this code can be used

    public int? Current_Uses { get; set; } = 0; // Current number of times this code has been used

    public int TeacherId { get; set; } // The teacher who created this discount code
    public Teacher Teacher { get; set; } // Navigation property to the teacher who created this discount code

    //  public ICollection<Student> Students { get; set; } = new List<Student>(); // Students who have used this discount code
}

public class DiscountCodeDisplay
{
    public int Id { get; set; }
    public string Code { get; set; }
    [Precision(8, 2)]

    public decimal Discount { get; set; } = 0.0m;
    public DateTime? ExpirationDate { get; set; } //= DateTime.UtcNow.AddYears(1); // Default to one year from now
    public bool IsActive { get; set; } = true; // Indicates if the discount code is currently active
    [Precision(8, 2)]

    public decimal Profit_Percentage { get; set; } = 0.0m; // Percentage of profit from the discount code

    public int? Max_Uses { get; set; } = 0; // Maximum number of times this code can be used

    public int? Current_Uses { get; set; } = 0; // Current number of times this code has been used

    public string TeacherName { get; set; } // The teacher who created this discount code

}
