namespace Education_Platform.Entity.Admin;

// Create Course
public class CreateCourse
{
    [Required]
    public string Name { get; set; }
    [Required]

    public string Description { get; set; }
    [Required]
    public decimal Price { get; set; }

    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]
    public decimal DiscountPercentage { get; set; } = 0;
    [Required]
    public decimal OfflinePrice { get; set; }
    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]

    public decimal OfflineDiscountPercentage { get; set; } = 0;

    [Required]

    public int StageId { get; set; }
    [Required]

    public int SemesterId { get; set; }
    [Required]

    public int StudyLevelId { get; set; }
    [Required]
    public List<int> Plans { get; set; } = new List<int>();

}




