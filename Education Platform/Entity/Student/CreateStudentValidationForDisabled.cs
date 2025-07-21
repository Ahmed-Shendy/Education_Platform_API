using Education_Platform.Entity.Common;
using Education_Platform.Settings;

namespace Education_Platform.Entity.Student;

public class CreateStudentValidationForDisabled : AbstractValidator<CreateStudentForDisabled>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public CreateStudentValidationForDisabled()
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


        RuleFor(x => x.PhotoPath)
          .SetValidator(new FileSizeValidator())
          .SetValidator(new BlockedSignaturesValidator())
          .NotEmpty()
          .WithMessage("PhotoPath is required.");


        RuleFor(x => x.PhotoPath)
            .Must((request, context) =>
            {
                var extension = Path.GetExtension(request.PhotoPath.FileName.ToLower());
                return FileSettings.AllowedImagesExtensions.Contains(extension);
            })
            .WithMessage("File extension is not allowed")
            .When(x => x.PhotoPath is not null);

        RuleFor(x => x.Last_educational_qualifications)
            .SetValidator(new FileSizeValidator())
            .SetValidator(new BlockedSignaturesValidator())
            .NotEmpty()
            .WithMessage("Last_educational_qualifications is required.");

        RuleFor(x => x.Medical_reports)
            .SetValidator(new FileSizeValidator())
            .SetValidator(new BlockedSignaturesValidator())
            .NotEmpty()
            .WithMessage("Medical_reports is required.");


    }
}