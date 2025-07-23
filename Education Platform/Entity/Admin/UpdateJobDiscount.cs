namespace Education_Platform.Entity.Admin;

// update JobDiscount

public class UpdateJobDiscount
{
    [Required]
    public int Id { get; set; }

    [Required]
    public decimal Discount { get; set; }
    [Required]
    public int Mex_Students { get; set; }
}




