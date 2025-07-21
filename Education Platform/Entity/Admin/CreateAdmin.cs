using Education_Platform.Entity.Parent;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Admin;

public class CreateAdmin
{
    [Required]
    public string Name { get; set; }

    public string? Phone { get; set; }

    public string? Job { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

}

// create StudyLevel
public class CreateStudyLevel
{
    [Required]
    public string Name { get; set; }

    public int StageId { get; set; } // Foreign key to Stage

}

// create Plan
public class CreatePlan
{
    [Required]
    public string Name { get; set; }
}
// CreatePlan_Levels
public class CreatePlan_Levels
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
    [Required]
    public decimal Price { get; set; }
    public decimal? Discount { get; set; }
}
// update Plan_Levels
public class UpdatePlan_Levels
{
    [Required]
    public int PlanId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
    [Required]
    public decimal Price { get; set; }
    public decimal? Discount { get; set; }
}

// create Stage
public class CreateStage
{
    [Required]
    public string Name { get; set; }
}

// add School_Class_Schedule
public class CreateSchoolClass
{
    [Required]
    public string Name { get; set; } = string.Empty; // Class name, e.g., "Class 1A"
    [Required]
    public int Capacity { get; set; } // Maximum number of students allowed in the class
    [Required]
    public int StudyLevelId { get; set; }
}
// UpdateSchoolClass
public class UpdateSchoolClass
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty; // Class name, e.g., "Class 1A"
    [Required]
    public int Capacity { get; set; } // Maximum number of students allowed in the class
    [Required]
    public int StudyLevelId { get; set; }
}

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
// update Course
public class UpdateCourse
{
    [Required]
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int StageId { get; set; }
    public int SemesterId { get; set; }
    public int StudyLevelId { get; set; }
    public int PlanId { get; set; }

}

// Create Exam
public class CreateExam
{
    [Required]
    public string Title { get; set; }
    [Required]

    public string Type { get; set; } // Final or anther
    [Required]

    public double Max_Grade { get; set; }  // 100
    [Required]

    public double Min_Grade { get; set; }  // 50 to success
    [Required]

    public TimeOnly StartTime { get; set; }
    [Required]

    public TimeOnly EndTime { get; set; }
    [Required]
    public DateOnly Date { get; set; } // Date of the exam


    public IFormFile Content { get; set; }
    [Required]

    public int StageId { get; set; }
    [Required]

    public int AcademicYearId { get; set; }
    [Required]

    public int CourseId { get; set; }
    [Required]

    public int SemesterId { get; set; }
    [Required]

    public int StudyLevelId { get; set; }
}

// Update Exam
public class UpdateExam
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Title { get; set; }
    [Required]
    public string Type { get; set; } // Final or anther
    [Required]
    public double Max_Grade { get; set; }  // 100
    [Required]
    public double Min_Grade { get; set; }  // 50 to success
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    [Required]
    public DateOnly Date { get; set; } // Date of the exam
    public IFormFile? Content { get; set; }
    [Required]
    public int StageId { get; set; }
    [Required]
    public int AcademicYearId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Required]
    public int SemesterId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
}

// Create Schedule
public class CreateSchedule
{
    [Required]
    public string Name { get; set; }
    [Required]
    public DateOnly Date { get; set; }
    [Required]
    public int SemesterId { get; set; }
    [Required]
    public int School_ClassId { get; set; } // Foreign key to School_Class

}
// Update Schedule
public class UpdateSchedule
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public DateOnly Date { get; set; }

}
// Add Lec to schedule
public class AddScheduleLec
{
    [Required]
    public int ScheduleId { get; set; }
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
}
// update Lec to schedule

public class UpdateScheduleLec
{
    [Required]
    public int Id { get; set; }
    [Required]
    public int ScheduleId { get; set; }
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
}
// Add CreateJobDiscount
public class CreateJobDiscount
{
    [Required]
    public string Job { get; set; } 
    [Required]
    public decimal Discount { get; set; }
    [Required]
    public int Mex_Students { get; set; }
}

// update JobDiscount

public class UpdateJobDiscount
{
    [Required]
    public int Id { get; set; }

    [Required]
    public decimal Discount { get; set; }
    [Required]
    public int Mex_Students { get; set; }
}

// Add CreateDiscountCode
public class CreateDiscountCode
{
    [Required]
    public string Code { get; set; } // Unique code for the discount
    [Required]
    public decimal Discount { get; set; } // Discount amount or percentage
    [Required]
    public DateTime? ExpirationDate { get; set; } // When the code expires
    [Required]
    public int Mex_Students { get; set; } // Maximum number of students who can use this code
    [Required]
    public decimal Profit_Percentage { get; set; }
    [Required]
    public int? Max_Uses { get; set; } = 0; // Maximum number of times this code can be used
    [Required]
    public int TeacherId { get; set; } // The teacher who created this discount code
}
// Update DiscountCode
public class UpdateDiscountCode
{
    [Required]
    public int Id { get; set; } // Unique identifier for the discount code
    [Required]
    public string Code { get; set; } // Unique code for the discount
    [Required]
    public decimal Discount { get; set; } // Discount amount or percentage
    [Required]
    public DateTime? ExpirationDate { get; set; } // When the code expires
    [Required]
    public int? Mex_Students { get; set; } // Maximum number of students who can use this code
    [Required]
    public decimal Profit_Percentage { get; set; }
    [Required]
    public int? Max_Uses { get; set; } = 0; // Maximum number of times this code can be used
}




