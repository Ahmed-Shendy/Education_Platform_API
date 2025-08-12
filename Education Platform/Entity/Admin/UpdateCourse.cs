namespace Education_Platform.Entity.Admin;

// update Course
public class UpdateCourse
{
    [Required]
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public decimal? DiscountPercentage { get; set; } 
    public int StageId { get; set; }
    public int SemesterId { get; set; }
    public int StudyLevelId { get; set; }
    public int PlanId { get; set; }

}




