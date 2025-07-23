namespace Education_Platform.Entity.Student;

public class CreateStudentFromExcelValidation : AbstractValidator<CreateStudentFromExcel>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public CreateStudentFromExcelValidation()
    {
        RuleFor(x => x.Name)
          .NotEmpty()
          .MinimumLength(3)
          .MaximumLength(50);

        RuleFor(x => x.SSN)
          .NotEmpty().WithMessage("SSN is required.")
          .Length(14).WithMessage("SSN must be exactly 14 digits.")
          .Matches(@"^\d{14}$").WithMessage("SSN must contain only digits.");


        RuleFor(x => x.Email)
             .NotEmpty()
             .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(8, 100)
            .Matches(Password)
            .WithMessage("Password should be at least 8 digits and should contains Lowercase , Digites and Uppercase");


    }
}