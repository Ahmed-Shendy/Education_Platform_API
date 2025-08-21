namespace Education_Platform.Entity.Admin;

// update JobDiscount

public class UpdateJobDiscount
{
    [Required]
    public int Id { get; set; }
    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]
    [Required]
    public decimal Discount { get; set; }
    [Required]
    public int Mex_Students { get; set; }
}




