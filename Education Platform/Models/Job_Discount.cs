namespace Education_Platform.Models;

public class Job_Discount
{
    public int Id { get; set; }

    public string Job { get; set; } = string.Empty;
    public decimal Discount { get; set; } = 0.0m;

    public int Mex_Students { get; set; }

    public ICollection<Parent> Parents { get; set; } = new List<Parent>();

}
