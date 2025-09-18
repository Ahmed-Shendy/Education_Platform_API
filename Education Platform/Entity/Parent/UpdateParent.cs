using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Parent;

public class UpdateParent
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    //[Required]
    //public string Country { get; set; }
    [Required]
    public string WhatsApp_number { get; set; }

    //[Required]

    //public string Governorate { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string Password { get; set; }

    public List<string>? AllPhones { get; set; } = [];
    public List<ParentJobDto>? Jobs { get; set; } = new();
}

public class ParentInfo
{


    public string FirstName { get; set; }
 
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
 
    //public string Country { get; set; }

    //public string Governorate { get; set; }

    public string Email { get; set; }

    public string WhatsApp_number { get; set; }

    public string Password { get; set; }

    public List<string>? AllPhones { get; set; } = [];
    public List<ParentJobDto>? Jobs { get; set; } = new();
}