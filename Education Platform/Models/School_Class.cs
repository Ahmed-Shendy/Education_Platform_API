namespace Education_Platform.Models;

public class School_Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Class name, e.g., "Class 1A"
    public int?  Capacity { get; set; } // Maximum number of students allowed in the class


    // set default value to 0
    
  //  public int CurrentStudent { get; set; } = 0;
    public int StudyLevelId { get; set; } // Foreign key to StudyLevel
    public StudyLevel StudyLevel { get; set; } = null!; // Navigation property to StudyLevel

    public ICollection<Student> Students { get; set; } = new List<Student>(); // List of students in the class

   // public ICollection<AcademicSchedule> academicSchedules { get; set; } = [];
   
    
    // public ICollection<CourseDetail> courseDetails { get; set; } = [];

    public ICollection<TeacherCourse> teaherAndSchoolClasses { get; set; } = new List<TeacherCourse>();

}





