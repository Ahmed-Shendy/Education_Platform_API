namespace Education_Platform.Models;

public class TeaherAndSchoolClasses
{
    public Teacher Teacher { get; set; }
    public int TeacherId { get; set; }

    public School_Class School_Class { get; set; }

    public int School_ClassId { get; set; }
}
