namespace Education_Platform.Models;

public class Plan
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public ICollection<Plans_Levels> Plans_Levels { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<CoursesPlan> CoursesPlans { get; set; } = new List<CoursesPlan>();
}


