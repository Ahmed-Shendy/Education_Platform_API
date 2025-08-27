namespace Education_Platform.Entity.Shared;

// add Display_Teacher
public class Display_Teacher
{
    public int Id { get; set; } 
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; } = null;
}


public class Display_DeleteTeacher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? DeletedTime { get; set; }
}
