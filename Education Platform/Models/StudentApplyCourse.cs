namespace Education_Platform.Models;

public class StudentApplyCourse
{
    public int StudentApplyId { get; set; }
    public StudentApply StudentApply { get; set; }

    public int CourseId { get; set; }
    public string CourseName { get; set; }

}

