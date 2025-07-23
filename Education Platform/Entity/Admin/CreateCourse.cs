namespace Education_Platform.Entity.Admin;

// Create Course
public class CreateCourse
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public int StageId { get; set; }
    public int SemesterId { get; set; }
    public int StudyLevelId { get; set; }
    public int AcademicYearId { get; set; }
    public int PlanId { get; set; }

}




