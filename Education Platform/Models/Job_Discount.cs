namespace Education_Platform.Models;

public class Job_Discount
{
    public int Id { get; set; }

    public string Job { get; set; } = string.Empty;

    [Precision(8, 2)]
    public decimal Discount { get; set; } = 0.0m;

    public int Mex_Students { get; set; }

    public ICollection<Parent> Parents { get; set; } = new List<Parent>();

}

public class Job_DiscountDisplay
{
    public int Id { get; set; }

    public string Job { get; set; }
    [Precision(8, 2)]

    public decimal Discount { get; set; } = 0.0m;

    public int Mex_Students { get; set; }

    public int Students_Count { get; set; } = 0;

}


public class Job_DiscountNames
{
    public int Id { get; set; }

    public string Job { get; set; }

}
