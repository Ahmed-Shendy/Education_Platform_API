namespace Education_Platform.Models;

public class Plans_Levels
{
    public int PlanId { get; set; }

    public int StudylevelId { get; set; }

    [Precision(10, 2)]

    public decimal Price { get; set; } = 0.0m;

    [Precision(10, 2)]
    
    public decimal? Discount { get; set; } = 0.0m;

    [Precision(10, 2)]
    
    public decimal FinalPrice =>  Price - (Price * (Discount ?? 0.0m));

    public StudyLevel StudyLevel { get; set; }

    public Plan Plan { get; set; }

}
