namespace Education_Platform.Entity.Admin;

// Update Schedule
public class UpdateSchedule
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public int AcademicYearId { get; set; } // Foreign key to AcademicYear

    [Required]
    public int ScheduleTimeId { get; set; } // Foreign key to ScheduleTime 


    [Required]
    public int SemesterId { get; set; } // Foreign key to Semester
    [Required]
    public int StudyLevelId { get; set; } // Foreign key to StudyLevel


}




