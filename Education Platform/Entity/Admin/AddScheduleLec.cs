namespace Education_Platform.Entity.Admin;

// Add Lec to schedule
public class AddScheduleLec
{
    [Required]
    public int ScheduleId { get; set; }
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
}




