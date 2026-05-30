namespace Education_Platform.Models;

public class StudentApply
{
    public int Id { get; set; }
  
    public string studentName { get; set; }
    public int studentId { get; set; }
    public int planId { get; set; }
    public string planName { get; set; }
    public int? scheduleTimeId { get; set; }
    public string? scheduleTimeName { get; set; }

    public int ParentId { get; set; }

    public Parent Parent { get; set; }
    public string StudyLevelName { get; set; }
    [Precision(8, 2)]

    public decimal TotlePrice { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.Now;
    public ICollection<StudentApplyCourse>? Courses { get; set; } = new List<StudentApplyCourse>();

}

