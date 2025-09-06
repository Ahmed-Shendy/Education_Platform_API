namespace Education_Platform.Errors;

// create JobError
public class JobError
{
    public static readonly Error JobNotFoundError =
        new("job.NotFound", "No job was found with the provided ID", StatusCodes.Status404NotFound);

    public static readonly Error JobDiscountRequestNotFound =
        new("job.DiscountRequestNotFound", "No job discount request was found for the provided parent", StatusCodes.Status404NotFound);

    public static readonly Error JobDiscountRequestAlreadyProcessed =
        new("job.DiscountRequestAlreadyProcessed", "This job discount request has already been processed", StatusCodes.Status400BadRequest);

    public static readonly Error JobDiscountRequestNotSaved =
        new("job.DiscountRequestNotSaved", "Job discount request could not be saved", StatusCodes.Status500InternalServerError);

    public static readonly Error JobDiscountRequestUpdateError =
        new("job.DiscountRequestUpdateError", "Job discount request could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error JobDiscountRequestDeleteError =
        new("job.DiscountRequestDeleteError", "Job discount request could not be deleted", StatusCodes.Status500InternalServerError);

    public static readonly Error ProofFileNotFound =
        new("job.ProofFileNotFound", "Proof of employment file was not found", StatusCodes.Status404NotFound);

    public static readonly Error InvalidJobDiscountStatus =
        new("job.InvalidDiscountStatus", "Invalid status for job discount request", StatusCodes.Status400BadRequest);
}