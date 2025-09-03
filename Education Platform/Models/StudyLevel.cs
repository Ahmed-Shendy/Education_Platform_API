namespace Education_Platform.Models;

public class StudyLevel
{
    public int Id { get; set; }
    public string Level { get; set; }

    public int? MaxStudntNumber { get; set; }

    public int? StageId { get; set; }
    public Stage? Stage { get; set; }

    public ICollection<Plans_Levels> Plans_Levels { get; set; } = [];
    public ICollection<Course> Courses { get; set; } = [];
    public ICollection<AcademicSchedule> AcademicSchedules { get; set; } = [];

    public ICollection<TeacherStudyLevel> TeacherStudyLevels { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<School_Class> School_Classes { get; set; } = [];

}

