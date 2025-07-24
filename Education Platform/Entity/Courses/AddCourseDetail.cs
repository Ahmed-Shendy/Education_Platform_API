using Education_Platform.Entity.Common;
using Education_Platform.Entity.Parent;

namespace Education_Platform.Entity.Courses;

public class AddCourseDetail
{
    [Required]
    public int CourseId { get; set; }
    [Required]
    public int Lecture { get; set; }
    public IFormFile? videoFile { get; set; }
    public IFormFile? SummaryFile { get; set; }

}
// display Course
public class displayCourseDetail
{
    public string CourseName { get; set; }
    public int Lecture { get; set; }
    public string? SummaryFile { get; set; }

}

public class AddCourseDetailValidation : AbstractValidator<AddCourseDetail>
{

    public AddCourseDetailValidation()
    {
        RuleFor(x => x.SummaryFile  )
          .NotEmpty()
        .SetValidator(new FileSizeValidator())
        .SetValidator(new BlockedSignaturesValidator())
        .When(x => x.SummaryFile is not null);

    }
}
