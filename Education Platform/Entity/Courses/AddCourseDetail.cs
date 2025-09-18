using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Shared;

namespace Education_Platform.Entity.Courses;

public class AddCourseDetail
{
    [Required]
    public int CourseId { get; set; }
    [Required]
    public int Lecture { get; set; }
    [Required]
    public string LectureVideo { get; set; }
    [Required]
    public string CartonVideo { get; set; }
    [Required]

    public IFormFile SummaryFile { get; set; }
    [Required]
    public IFormFile CartonVideoSummaryFile { get; set; }


}


public class UpdateCourseDetail
{
    [Required]
    public int Id { get; set; } // Assuming Id is the primary key for CourseDetail
    [Required]
    public string LectureVideo { get; set; }
    [Required]
    public string CartonVideo { get; set; }
    public IFormFile? SummaryFile { get; set; }
    public IFormFile? CartonVideoSummaryFile { get; set; }


}

public class AddCartoVideo
{
    [Required]
    public int CourseId { get; set; }
    [Required]
    public int Lecture { get; set; }    
    [Required]
    public string videoFile { get; set; }

}



public class StudyLevelDto
{
   // public int Id { get; set; }
    public string Level { get; set; }
    public List<SemesterDto> Semesters { get; set; } = new List<SemesterDto>();
}

public class SemesterDto
{
     public int Id { get; set; }
    public string Name { get; set; }
    public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
}

public class CourseDto
{
   // public int Id { get; set; }
    public string Name { get; set; }

    public string? Year { get; set; }
}
public class StudentInfoDto
{
    public List<StudyLevelDto> StudyLevels { get; set; } = new List<StudyLevelDto>();
}

public class Display_CourseForTeacher
{
    public int teacherId { set; get; }
    public string TeacherName { set; get; }
    public string? photo { get; set; }

}



public class AllPlansLevelsSemestersDto
{
    public int planId { get; set; }
    public string planName { get; set; }
    public int academicYearId { get; set; }
    public string academicYearName { get; set; } // like 2023-2024
    public List<AllCoursesDto_StudyLevel> Levels { get; set; } = new List<AllCoursesDto_StudyLevel>();

}
public class AllCoursesDto_StudyLevel
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<AllCoursesDto_StudyLevel_Semester> semesters { get; set; } = new List<AllCoursesDto_StudyLevel_Semester>();

}
public class AllCoursesDto_StudyLevel_Semester
{
    public int Id { get; set; }
    public string Name { get; set; }
}
public class AllCoursesDto_StudyLevel_Semester_Course
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // online
    public decimal onlineOldPrice { get; set; }
    public decimal onlineFinalPrice { get; set; }
    public decimal onlineDiscountPercentage { get; set; } = 0;


    // Offline
    public decimal OfflineOldPrice { get; set; }
    public decimal OfflineFinalPrice { get; set; }
    public decimal OfflineDiscountPercentage { get; set; } = 0;
    public List<CoursesInPlan> coursesInPlans { get; set; } = new List<CoursesInPlan>();
    public List<CourseTeacher> Teachers { get; set; } = [];

}
public class CoursesInPlan
{
    public int? PlanId { get; set; }
    public string? PlanName { get; set; }
}

// DTOs for the response
public class CourseVideosDisplayDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public List<CoursesLecsturesDto> Lectures { get; set; } = new();
}

public class CoursesLecsturesDto
{
    public int Lecture { get; set; }
    public string videoName { get; set; }
}
