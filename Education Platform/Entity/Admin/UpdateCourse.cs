namespace Education_Platform.Entity.Admin;

// update Course
public class UpdateCourse
{
    [Required]
    public int Id { get; set; }
    [Required]

    public string Name { get; set; }
    public string? Description { get; set; }
    [Required]
    public decimal Price { get; set; }

    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]
    public decimal DiscountPercentage { get; set; } = 0;
    [Required]
    public decimal OfflinePrice { get; set; }
    [Required]
    public decimal OfflineDiscountPercentage { get; set; } = 0;
    [Required]

    public int StageId { get; set; }
    [Required]

    public int SemesterId { get; set; }
    [Required]

    public int StudyLevelId { get; set; }
    [Required]
    public int AcademicYearId { get; set; }
    [Required]
    public List<int> Plans { get; set; } = new List<int>();

}

public class UpdateCourseInfo
{
    [Required]
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    [Required]
    public decimal Price { get; set; }
    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]
    public decimal? DiscountPercentage { get; set; }
    public int StageId { get; set; }
    public string StageName { get; set; } = string.Empty; // like Primary, Secondary, etc.
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty; // like First Semester, Second Semester, etc.
    public int StudyLevelId { get; set; }
    public string StudyLevelName { get; set; } = string.Empty; // like Primary, Secondary, etc.
    public string AcademicYearName { get; set; } = string.Empty; // like 2023-2024
    public int AcademicYearId { get; set; }
    public List<UpdateCoursePlans>? plans { get; set; } // like Basic, Premium, etc.

}
public class UpdateCoursePlans
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // like Basic, Premium, etc.
}




