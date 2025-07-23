namespace Education_Platform.Entity.Admin;

// Update Schedule
public class UpdateSchedule
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public DateOnly Date { get; set; }

}




