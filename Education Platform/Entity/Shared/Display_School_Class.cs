namespace Education_Platform.Entity.Shared;

public class Display_School_Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Class name, e.g., "Class 1A"
    public int? Capacity { get; set; } // Maximum number of students allowed in the class

}
