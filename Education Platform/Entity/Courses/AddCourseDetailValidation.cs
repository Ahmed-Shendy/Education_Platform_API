using Education_Platform.Entity.Common;

namespace Education_Platform.Entity.Courses;

public class AddCourseDetailValidation : AbstractValidator<AddCourseDetail>
{

    public AddCourseDetailValidation()
    {
        RuleFor(x => x.SummaryFile  )
          .NotEmpty()
        //.SetValidator(new FileSizeValidator())
        .SetValidator(new BlockedSignaturesValidator())
        .When(x => x.SummaryFile is not null);

    }
}
