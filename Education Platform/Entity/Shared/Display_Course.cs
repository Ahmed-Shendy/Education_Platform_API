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
public class Display_CourseForStudent
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? semsterName { get; set; } 
    public string StudyLevel { get; set; }

    public int? TeacherId { get; set; }
    public string? TeacherName { get; set; } 

}

public class Display_CourseForPlan 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; } = string.Empty;
    public string StudyLevel { get; set; } = string.Empty; // The study level of the course

    public string semesterName { get; set; } = string.Empty; // The semester of the course
    public decimal OldPrice { get; set; } = 0.0m;

    public decimal FinalPrice { get; set; } = 0.0m; // Price after applying any discounts
}