namespace Education_Platform.Models;

public class ParentJob
{
    public int ParentId { get; set; }
    public string Job { get; set; }
    public string Gender { get; set; }

    public Parent Parent { get; set; }
}

