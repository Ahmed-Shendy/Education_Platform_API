namespace Education_Platform.Errors;

// Add SemesterErrors
public class SemesterErrors
{
    public static readonly Error SemesterNotFoundError =
        new("semester.NotFound", "No semester was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error SemesterDeleteError =
        new("semester.DeleteError", "Semester could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error SemesterUpdateError =
        new("semester.UpdateError", "Semester could not be updated", StatusCodes.Status500InternalServerError);
}
