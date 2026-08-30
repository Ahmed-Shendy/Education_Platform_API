using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.User;

public class userLogin
{

    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 8, ErrorMessage = "Password must be at least 8 to 50 characters long")]
    public string Password { get; set; }

}


public class  UserLogout
{
    [Required]
    public string UserId { get; set; }
    [Required]
    public string RefToken { get; set; }

}



//public class CreateuserLoginValidation : AbstractValidator<userLogin>
//{
//    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

//    public CreateuserLoginValidation()
//    {


//        RuleFor(x => x.Email)
//             .NotEmpty()
//             .EmailAddress();



//        RuleFor(x => x.Password)
//            .NotEmpty()
//            .Length(8, 100)
//            .Matches(Password)
//            .WithMessage("Password should be at least 8 digits and should contains Lowercase , Digites and Uppercase");

//    }
//}
