namespace Education_Platform.Entity.Admin;

public class CreateAdmintValidation : AbstractValidator<CreateAdmin>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public CreateAdmintValidation()
    {


        RuleFor(x => x.Email)
             .NotEmpty()
             .EmailAddress();

        RuleFor(x => x.SSN)
          .NotEmpty().WithMessage("SSN is required.")
          .Length(14).WithMessage("SSN must be exactly 14 digits.")
          .Matches(@"^\d{14}$").WithMessage("SSN must contain only digits.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(8, 100)
            .Matches(Password)
            .WithMessage("Password should be at least 8 digits and should contains Lowercase , Digites and Uppercase");

    }
}
