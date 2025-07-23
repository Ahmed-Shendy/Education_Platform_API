namespace Education_Platform.Entity.Admin;

// CreatePlan_Levels
public class CreatePlan_Levels
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
    [Required]
    public decimal Price { get; set; }
    public decimal? Discount { get; set; }
}




