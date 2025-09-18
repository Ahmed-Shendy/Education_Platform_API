using Education_Platform.Entity.Shared;

namespace Education_Platform.Entity.Plans;

// Add this DTO class if not already defined elsewhere
public class PlanDetails
{
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<StudyLevelPriceDetail> StudyLevels { get; set; } = [];
}

public class StudyLevelPriceDetail
{
    public string StudyLevelName { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public decimal OldPrice { get; set; }
    public decimal? Descount { get; set; } = 0.0m; // Optional discount for the study level
    public decimal? FinalPrice { get; set; }
}

public class EnrollStudentInPlan
{
    [Required]
    public int PlanId { get; set; }

    [Required]
    public int schedulTimeId { get; set; } 
    [Required]
    public int studentId { get; set; } // The student being enrolled in the plan
    [Required]
    public int parentId { get; set; } // The parent who is enrolling the student

}

public class GetPlanPrice
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int studentId { get; set; } // The student being enrolled in the plan
    [Required]
    public int parentId { get; set; } // The parent who is enrolling the student

   // public string? DiscountCode { get; set; } = string.Empty; // Optional discount code for the plan enrollment

}

public class EnrollStudentInPlanCourse
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int studentId { get; set; } // The student being enrolled in the plan
    [Required]
    public int parentId { get; set; } // The parent who is enrolling the student


   // public string? DiscountCode { get; set; } = string.Empty; // Optional discount code for the plan enrollment

}


public class EnrollStudentInCourse
{


    [Required]
    public int PlanId { get; set; }
    [Required]
    public int studentId { get; set; } // The student being enrolled in the plan

    public int? schedulTimeId { get; set; }

    [Required]
    public List<int> courses { get; set; } = []; // The parent who is enrolling the student

}
public class ReturnPrice
{
    public string levelName { get; set; } = string.Empty;
    public int studyLevelId { get; set; }
    public string semsterName { get; set; } = string.Empty;
    public int semsterId { get; set; }
    public string studentName { get; set; } = string.Empty;   
    public decimal OldPrice { get; set; }
    public decimal FinalPrice { get; set; }

    //public bool IsCanEnrolle { get; set; }

    public List<string> Courses { get; set; } = [];
}

public class OnlinCoursePlanDetails
{
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<AllLevelsInPlan> AllLevels { get; set; } = new List<AllLevelsInPlan>();
}

public class AllLevelsInPlan
{
    public int LevelId { get; set; }

    public string LevelName { get; set; } = string.Empty;
}


public class PlanCourseDetails
{
    public string PlanName { get; set; }
    public string LevelName { get; set; }
    public List<OnlineCourseDetails> Courses { get; set; } = new List<OnlineCourseDetails>();
}
public class OnlineCourseDetails
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } 
    public string Description { get; set; }
    public int SemesterId { get; set; }
    public List<CourseTeacher> Teachers { get; set; } = [];

    public decimal Price { get; set; }
    public decimal? Discount { get; set; } = 0.0m;
    public decimal FinalPrice => Price - (Price * (Discount ?? 0.0m));

}

public class EnrollStudentInCourseOffline
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int studentId { get; set; } // The student being enrolled in the plan
    [Required]
    public int courseId { get; set; } // The parent who is enrolling the student
    [Required]
    public int teacherId { get; set; } // The teacher who is teaching the course

}