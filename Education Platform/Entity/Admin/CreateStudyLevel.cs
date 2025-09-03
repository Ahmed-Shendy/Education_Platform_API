namespace Education_Platform.Entity.Admin;

// create StudyLevel
public class CreateStudyLevel
{
    [Required]
    public string Name { get; set; }

    [Required]
    public int MaxStudntNumber { get; set; }
    [Required]
    public int StageId { get; set; } 
}


public class UpdateStudyLevel
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }

    [Required]
    public int MaxStudntNumber { get; set; }
}




