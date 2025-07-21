namespace Education_Platform.Models;

public class TeacherStudyLevel
{
    public int TeacherId { get; set; }
    public int StudyLevelId { get; set; }

    public Teacher Teacher { get; set; }
    public StudyLevel StudyLevel { get; set; }
}

