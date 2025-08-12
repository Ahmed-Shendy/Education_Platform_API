using Education_Platform.Entity.Parent;

namespace Education_Platform.Entity.Courses;

public class AddCourseDetail
{
    [Required]
    public int CourseId { get; set; }
    [Required]
    public int Lecture { get; set; }
    [Required]
    public int School_ClassId { get; set; }
    public IFormFile? videoFile { get; set; }
    public IFormFile? SummaryFile { get; set; }

}

public class AddCartoVideo
{
    [Required]
    public int CourseId { get; set; }
    [Required]
    public int Lecture { get; set; }
    [Required]
    public IFormFile videoFile { get; set; }

}



public class StudyLevelDto
{
    public int Id { get; set; }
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
    public int Id { get; set; }
    public string Name { get; set; }
}
public class StudentInfoDto
{
    public int StudentId { get; set; }
    public List<StudyLevelDto> StudyLevels { get; set; } = new List<StudyLevelDto>();
}
