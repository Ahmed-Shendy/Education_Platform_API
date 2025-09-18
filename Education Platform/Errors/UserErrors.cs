using Microsoft.AspNetCore.Http.HttpResults;

namespace Education_Platform.Errors;

public class UserErrors
{

    public static readonly Error UserNotFoundError =
        new("user.NotFound", "No user was found ", StatusCodes.Status404NotFound);
    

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
        new("user.DeleteError", Description: "User could not be deleted", StatusCodes.Status500InternalServerError);

    public static readonly Error UserUpdateError =
        new("user.UpdateError", Description: "User could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error PhotoUploadError =
        new("user.PhotoUploadError", Description: "Error uploading photo", StatusCodes.Status500InternalServerError);

    public static readonly Error SSNUniqueError =
        new("user.SSNUniqueError", "SSN must be unique", StatusCodes.Status400BadRequest);
 
    public static readonly Error PasswordUpdateFailed =
        new("user.PasswordUpdateFailed", "Password could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error UserCreationFailed =
        new("user.CreationFailed", "User could not be created", StatusCodes.Status500InternalServerError);

    public static readonly Error LookUser =
     new("User.LookUser", "Looked user For 5 Minutes", StatusCodes.Status400BadRequest);


    public static readonly Error InvalidToken =
       new("user.InvalidToken", " حدث خطاء اعد التسجيل مره اخري", StatusCodes.Status404NotFound);

    public static readonly Error EmailNotConfirmed =
       new("User.EmailNotConfirmed", "your Email Not Confirmed From Admin", StatusCodes.Status404NotFound);
    // add ActiveAnotherDivce
    public static readonly Error ActiveAnotherDivce =
       new("User.ActiveAtentherDivce", "⚠️ لا يمكنك تسجيل الدخول. لقد قمت بالفعل بتسجيل الدخول من جهاز آخر. يرجى تسجيل الخروج أولاً", StatusCodes.Status404NotFound);

    // add UserAlreadyConfirmedError
    public static readonly Error UserAlreadyConfirmedError =
        new("user.AlreadyConfirmed", "User email is already confirmed", StatusCodes.Status400BadRequest);
    // add FileNotFoundError
    public static readonly Error FileNotFoundError =
        new("user.FileNotFound", "The specified file was not found", StatusCodes.Status404NotFound);
    //add FileUploadError
    public static readonly Error FileUploadError =
        new("user.FileUploadError", "Error uploading file", StatusCodes.Status500InternalServerError);
    
    public static readonly Error UnAuthorized =
        new("user.UnAuthorized", "You are not authorized to perform this action", StatusCodes.Status401Unauthorized);
    // add userShoudActiveToUseThisEndpoint
    public static readonly Error userShoudActiveToUseThisEndpoint =
        new("user.userShoudActiveToUseThisEndpoint", "Your account is not active. Please contact support.", StatusCodes.Status403Forbidden);






}
