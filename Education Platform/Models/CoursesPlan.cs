namespace Education_Platform.Models;

public class CoursesPlan
{
    public int CourseId { get; set; }
    public int PlanId { get; set; }
    public Course Course { get; set; }
    public Plan Plan { get; set; }
}



