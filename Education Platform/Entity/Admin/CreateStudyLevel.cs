namespace Education_Platform.Entity.Admin;

// create StudyLevel
public class CreateStudyLevel
{
    [Required]
    public string Name { get; set; }

    public int StageId { get; set; } // Foreign key to Stage

}


public class UpdateStudyLevel
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
}




