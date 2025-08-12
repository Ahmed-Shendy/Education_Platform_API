using Education_Platform.Entity.Shared;

namespace Education_Platform.Entity.Admin;

public class StudyLevelWithSchoolClasses
{
    public int Id { get; set; } // Study Level ID
    public string Name { get; set; } // Study Level Name
    public List<Display_School_Class> SchoolClasses { get; set; } = new List<Display_School_Class>(); // List of School Classes associated with the Study Level
}



