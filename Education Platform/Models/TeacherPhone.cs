namespace Education_Platform.Models;

public class TeacherPhone
{
    public string PhoneNumber { get; set; } // Phone number of the teacher
    public int TeacherId { get; set; } // Foreign Key to Teacher
    // Navigation property
    public Teacher Teacher { get; set; } // Reference to the Teacher entity
}
