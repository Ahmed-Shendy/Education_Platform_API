namespace Education_Platform.Errors;

// CourseErrors
public class CourseErrors
{
    public static readonly Error CourseNotFoundError =
        new("course.NotFound", "No course was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error CourseDeleteError =
        new("course.DeleteError", "Course could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error CourseUpdateError =
        new("course.UpdateError", "Course could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error CourseCreateError =
        new("course.CreateError", "Course could not be created", StatusCodes.Status500InternalServerError);
    //add LectureAlreadyExistsError
    public static readonly Error LectureAlreadyExistsError =
        new("course.LectureAlreadyExists", "Lecture already exists for this course", StatusCodes.Status400BadRequest);
}
