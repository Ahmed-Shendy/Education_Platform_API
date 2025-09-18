using Education_Platform.Entity.Common;
using Education_Platform.Settings;

namespace Education_Platform.Entity.Student;

// 

public class updateStudentApplicationFormValidation : AbstractValidator<updateStudentApplicationForm>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public updateStudentApplicationFormValidation()
    {


        //RuleFor(x => x.SSN)
        //  .NotEmpty().WithMessage("SSN is required.")
        //  .Length(14).WithMessage("SSN must be exactly 14 digits.")
        //  .Matches(@"^\d{14}$").WithMessage("SSN must contain only digits.");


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
            // .WithMessage("PhotoPath is required.");
            .When(x => x.PhotoPath is not null);



        RuleFor(x => x.PhotoPath)
            .Must((request, context) =>
            {
                var extension = Path.GetExtension(request.PhotoPath.FileName.ToLower());
                return FileSettings.AllowedImagesExtensions.Contains(extension);
            })
            .WithMessage("File extension is not allowed")
            .When(x => x.PhotoPath is not null);

        RuleFor(x => x.Last_educational)
            .SetValidator(new FileSizeValidator())
            .SetValidator(new BlockedSignaturesValidator())
            .WithMessage("Last_educational_qualifications is required.")
            .When(x => x.Last_educational is not null);

        RuleFor(x => x.Medical_reportsFile)
            .SetValidator(new FileSizeValidator())
            .SetValidator(new BlockedSignaturesValidator())

            .WithMessage("Medical_reports is required.")
            .When(x => x.Medical_reportsFile is not null);


    }
}