using Education_Platform.Entity.Common;

namespace Education_Platform.Entity.Admin;

public class CreateExamValidation : AbstractValidator<CreateExam>
{
    private const string Password = "(?=(.*[0-9]))(?=.*[a-z])(?=(.*[A-Z]))";

    public CreateExamValidation()
    {
        RuleFor(x => x.Content)
          .NotEmpty()
        .SetValidator(new FileSizeValidator())
        .SetValidator(new BlockedSignaturesValidator())
        .When(x => x.Content is not null);

    }
}
