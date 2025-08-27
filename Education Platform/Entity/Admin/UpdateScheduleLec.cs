namespace Education_Platform.Entity.Admin;

// update Lec to schedule

public class UpdateScheduleLec
{
    [Required]
    public int Id { get; set; }
    [Required]
    public int ScheduleDayesId { get; set; }
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
}




