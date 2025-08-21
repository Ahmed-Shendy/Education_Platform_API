namespace Education_Platform.Models;

public class AcademicYearSemester
{
    public Semester Semester { get; set; } // Navigation property to Semester
    public int SemesterId { get; set; } // Foreign key to Semester

    public int academicYearId { get; set; } // Foreign key to AcademicSchedule
    public AcademicYear academicYear { get; set; }  // Navigation property to AcademicSchedule

}



