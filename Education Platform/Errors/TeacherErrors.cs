namespace Education_Platform.Errors;

public class TeacherErrors
{
    // teacher not found error
    public static readonly Error TeacherNotFoundError =
        new("teacher.NotFound", "No teacher was found with the provided ID", StatusCodes.Status404NotFound);
    // TeacherNullReferenceError
    public static readonly Error TeacherNullReferenceError =
        new("teacher.NullReference", "Teacher object is null", StatusCodes.Status400BadRequest);
}
