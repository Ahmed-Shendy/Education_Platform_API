namespace Education_Platform.Entity.Shared;

public class Display_Course
{
    public int Id { get; set; }
    public string Name { get; set; }

}

public class Display_Courses
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }

    public List<CourseTeacher> Teachers { get; set; } = [] ;


}
public class CourseTeacher
{
    public int Id { get; set; }
    public string Name { get; set; }

    public string? photo { get; set; } = string.Empty;

}