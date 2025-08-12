using Education_Platform.Entity.Common;

namespace Education_Platform.Entity.Parent;

public class uploadParentFileValidation : AbstractValidator<uploadParentFile>
{


    public uploadParentFileValidation()
    {


        RuleFor(x => x.ProofEmploymentFile)
            .NotEmpty()
          .SetValidator(new FileSizeValidator())
          .SetValidator(new BlockedSignaturesValidator())
          .NotEmpty();


    }
}