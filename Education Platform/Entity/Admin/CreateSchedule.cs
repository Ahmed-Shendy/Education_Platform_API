namespace Education_Platform.Entity.Admin;

// Create Schedule
public class CreateSchedule
{
    [Required]
    public string Name { get; set; }
    [Required]
    public int AcademicYearId { get; set; } // Foreign key to AcademicYear

    [Required]
    public int SemesterId { get; set; } // Foreign key to Semester
    [Required]
    public int StudyLevelId { get; set; } // Foreign key to StudyLevel
    [Required]
    public int ScheduleTimeId { get; set; } // Foreign key to ScheduleTime 


}

public class CreateScheduleDay
{
    [Required]
    public int AcademicScheduleId { get; set; } // Foreign key to AcademicSchedule
    [Required]
    public string DayName { get; set; } // e.g., "Monday", "Tuesday"

}

public class UpdateScheduleDay
{
    [Required]
    public int Id { get; set; } // Primary key for ScheduleDay
    [Required]
    public string DayName { get; set; } // e.g., "Monday", "Tuesday"

}




