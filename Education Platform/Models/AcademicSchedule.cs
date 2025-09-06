using System.ComponentModel.DataAnnotations.Schema;

namespace Education_Platform.Models;

public class AcademicSchedule
{
    public int Id { get; set; }
    public string Name { get; set; }
    //public DateOnly Date { get; set; }
    public Semester Semester { get; set; } = null!; // Navigation property to Semester
    public int SemesterId { get; set; } // Foreign key to Semester
   
    public StudyLevel StudyLevel { get; set; } = null!; // Navigation property to StudyLevel

    public int StudyLevelId { get; set; } // Foreign key to StudyLevel

    public AcademicYear AcademicYear { get; set; } = null!; // Navigation property to AcademicYear
    public int AcademicYearId { get; set; } // Foreign key to AcademicYear

    public ScheduleTime? scheduleTime { get; set; } = null!; // Navigation property to ScheduleTime
    public int? ScheduleTimeId { get; set; } // Foreign key to ScheduleTime


    // public int? School_ClassId { get; set; } // Foreign key to School_Class
    // public School_Class? School_Class { get; set; } = null!; // Navigation property to School_Class 

    public ICollection<ScheduleDayes> scheduleDayes { get; set; } = [];


}
