namespace Education_Platform.Entity.Parent;

public class UpdateParentValidation : AbstractValidator<UpdateParent>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public UpdateParentValidation()
    {
      
        RuleFor(x => x.Email)
             .NotEmpty()
             .EmailAddress();
        
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First Name is required.");

        RuleFor(x => x.SecondName)
            .NotEmpty()
            .WithMessage("Second Name is required.");

        //RuleFor(x => x.Country)
        //    .NotEmpty()
        //    .WithMessage("Country is required.");

        //RuleFor(x => x.Governorate)
        //    .NotEmpty()
        //    .WithMessage("Governorate is required.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(8, 100)
            .Matches(Password)
            .WithMessage("Password should be at least 8 digits and should contains Lowercase , Digites and Uppercase");

    }
}
