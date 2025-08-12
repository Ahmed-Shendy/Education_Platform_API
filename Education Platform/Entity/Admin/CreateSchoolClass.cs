namespace Education_Platform.Entity.Admin;

// add School_Class_Schedule
public class CreateSchoolClass
{
    [Required]
    public string Name { get; set; } = string.Empty; // Class name, e.g., "Class 1A"
    [Required]
    public int Capacity { get; set; } // Maximum number of students allowed in the class
    [Required]
    public int StudyLevelId { get; set; }


}




