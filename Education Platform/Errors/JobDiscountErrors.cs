namespace Education_Platform.Errors;

// add JobDiscountErrors
public class JobDiscountErrors
{
    public static readonly Error JobDiscountNotFoundError =
        new("job_discount.NotFound", "No job discount was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error JobDiscountDeleteError =
        new("job_discount.DeleteError", "Job discount could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error JobDiscountUpdateError =
        new("job_discount.UpdateError", "Job discount could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error JobDiscountCreationError =
        new("job_discount.CreationError", "Job discount could not be created", StatusCodes.Status500InternalServerError);
}
