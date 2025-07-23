namespace Education_Platform.Entity.Admin;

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




