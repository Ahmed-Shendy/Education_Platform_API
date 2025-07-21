using Education_Platform.Entity.Common;
using Education_Platform.Settings;

namespace Education_Platform.Entity.Student;

public class UpdateStudentValidation : AbstractValidator<UpdateStudent>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public UpdateStudentValidation()
    {
        RuleFor(x => x.Name)
          .NotEmpty()
          .MinimumLength(3)
          .MaximumLength(50);


        RuleFor(x => x.Email)
             .NotEmpty()
             .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(8, 100)
            .Matches(Password)
            .WithMessage("Password should be at least 8 digits and should contains Lowercase , Digites and Uppercase");


        RuleFor(x => x.PhotoPath)
          .SetValidator(new FileSizeValidator()!)
          .SetValidator(new BlockedSignaturesValidator()!)
          .When(x => x.PhotoPath is not null);
        // .WithMessage("PhotoPath is required.");


        RuleFor(x => x.PhotoPath)
            .Must((request, context) =>
            {
                var extension = Path.GetExtension(request.PhotoPath!.FileName.ToLower());
                return FileSettings.AllowedImagesExtensions.Contains(extension);
            })
            .WithMessage("File extension is not allowed")
            .When(x => x.PhotoPath is not null);

    }
}

