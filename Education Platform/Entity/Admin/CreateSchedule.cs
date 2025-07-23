namespace Education_Platform.Entity.Admin;

// Create Schedule
public class CreateSchedule
{
    [Required]
    public string Name { get; set; }
    [Required]
    public DateOnly Date { get; set; }
    [Required]
    public int SemesterId { get; set; }
    [Required]
    public int School_ClassId { get; set; } // Foreign key to School_Class

}




