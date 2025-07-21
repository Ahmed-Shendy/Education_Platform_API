

namespace Education_Platform.Entity.Admin;

public class CreateAcademicYear
{
    [Required]
    public DateOnly StartDate { get; set; }
    [Required]
    public DateOnly EndDate { get; set; }
}

