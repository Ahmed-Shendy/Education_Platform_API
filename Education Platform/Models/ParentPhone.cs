namespace Education_Platform.Models;

public class ParentPhone
{
    public int ParentId { get; set; }
    public string Phone { get; set; }

    public Parent Parent { get; set; }
}
