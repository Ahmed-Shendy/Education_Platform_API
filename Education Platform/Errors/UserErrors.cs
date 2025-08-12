using Microsoft.AspNetCore.Http.HttpResults;

namespace Education_Platform.Errors;

public class UserErrors
{

    public static readonly Error UserNotFoundError =
        new("user.NotFound", "No user was found with the provided ID", StatusCodes.Status404NotFound);
    

    public static readonly Error UserDeleteError =
        new("user.DeleteError", "User could not be deleted", StatusCodes.Status500InternalServerError);

    //null reference error
    public static readonly Error userNullReferenceError =
        new("user.NullReference", "user object is null", StatusCodes.Status400BadRequest);
    //Student not saved error
    public static readonly Error NotSavedError =
        new("user.NotSaved", "user could not be saved", StatusCodes.Status500InternalServerError);
    //Email must Unque
    public static readonly Error EmailUnque =
      new("User.EmailUnque", "Email must unique", StatusCodes.Status400BadRequest);
  
    public static readonly Error NotDeletedError =
        new("user.DeleteError", "User could not be deleted", StatusCodes.Status500InternalServerError);

    public static readonly Error UserUpdateError =
        new("user.UpdateError", "User could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error PhotoUploadError =
        new("user.PhotoUploadError", "Error uploading photo", StatusCodes.Status500InternalServerError);

    public static readonly Error SSNUniqueError =
        new("user.SSNUniqueError", "SSN must be unique", StatusCodes.Status400BadRequest);
 
    public static readonly Error PasswordUpdateFailed =
        new("user.PasswordUpdateFailed", "Password could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error UserCreationFailed =
        new("user.CreationFailed", "User could not be created", StatusCodes.Status500InternalServerError);

    public static readonly Error LookUser =
     new("User.LookUser", "Looked user For 5 Minutes", StatusCodes.Status400BadRequest);


    public static readonly Error InvalidToken =
       new("User.InvalidToken", "Token is not Right", StatusCodes.Status404NotFound);

    public static readonly Error EmailNotConfirmed =
       new("User.EmailNotConfirmed", "your Email Not Confirmed From Admin", StatusCodes.Status404NotFound);


    // add UserAlreadyConfirmedError
    public static readonly Error UserAlreadyConfirmedError =
        new("user.AlreadyConfirmed", "User email is already confirmed", StatusCodes.Status400BadRequest);
    // add FileNotFoundError
    public static readonly Error FileNotFoundError =
        new("user.FileNotFound", "The specified file was not found", StatusCodes.Status404NotFound);
    //add FileUploadError
    public static readonly Error FileUploadError =
        new("user.FileUploadError", "Error uploading file", StatusCodes.Status500InternalServerError);

}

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