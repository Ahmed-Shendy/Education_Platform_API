namespace Education_Platform.Entity.Shared;

public class All_AcademicYears
{
    public int Id { get; set; }
    public string Date { get; set; }

    public bool IsCurrent { get; set; } = false; // Indicates if this is the current academic year

}
