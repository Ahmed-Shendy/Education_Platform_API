namespace Education_Platform.Entity.Student;

public class StudentApplication
{ 
    public int Id { get; set; }

    public int? ParentId { get; set; }
    public string Name { get; set; }
    public string? Photo { get; set; }
    public string? Stage { get; set; }
    public string? Study_Level { get; set; }
    public string? plan { get; set; }
    public bool? IsPayed  { get; set; } = false; // Indicates if the student has paid their fees
}


public class  ParentStudent
{
    public int Id { get; set; }
    public string Name { get; set; }
}
