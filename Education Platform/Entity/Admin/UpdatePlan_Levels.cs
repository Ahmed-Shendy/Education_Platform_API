namespace Education_Platform.Entity.Admin;

// update Plan_Levels
public class UpdatePlan_Levels
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
    [Required]
    public decimal Price { get; set; }
    public decimal? Discount { get; set; }
}




