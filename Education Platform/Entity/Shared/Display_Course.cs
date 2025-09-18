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
    public string PlanName { get; set; } = string.Empty; // The name of the plan
    public string studentName { get; set; } = string.Empty; // The name of the student
   // public int? IsHaveSchedulId { get; set; } 
    public string StudyLevel { get; set; } = string.Empty; // The study level of the course
    public string semesterName { get; set; } = string.Empty; // The semester of the course
   // public bool IsCanEnrolle { get; set; }

    public List<coursePrice> courses { get; set; } = new List<coursePrice>(); // List of courses with their prices

}

public class  coursePrice
{
    public int courseId { get; set; }
    public string courseName { get; set; } = string.Empty;
    public bool IsEnrolled { get; set; }
    public decimal oldPrice { get; set; }
    public decimal finalPrice { get; set; }
}