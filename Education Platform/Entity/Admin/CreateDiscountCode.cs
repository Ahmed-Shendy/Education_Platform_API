namespace Education_Platform.Entity.Admin;

// Add CreateDiscountCode
public class CreateDiscountCode
{
    [Required]
    public string Code { get; set; } // Unique code for the discount
    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]
    [Required]
    public decimal Discount { get; set; } // Discount amount or percentage
    [Required]
    public DateTime? ExpirationDate { get; set; } // When the code expires
    [Required]
    public decimal Profit_Percentage { get; set; }
    [Required]
    public int? Max_Uses { get; set; } = 0; // Maximum number of times this code can be used
    [Required]
    public int TeacherId { get; set; } // The teacher who created this discount code
}




