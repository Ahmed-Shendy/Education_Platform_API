namespace Education_Platform.Errors;

public class TeacherErrors
{
    // teacher not found error
    public static readonly Error TeacherNotFoundError =
        new("teacher.NotFound", "No teacher was found with the provided ID", StatusCodes.Status404NotFound);
    // TeacherNullReferenceError
    public static readonly Error TeacherNullReferenceError =
        new("teacher.NullReference", "Teacher object is null", StatusCodes.Status400BadRequest);
    // add TeacherNotAvailableError
    public static readonly Error TeacherNotAvailableError =
        new("teacher.NotAvailable", "Teacher is not available for this operation", StatusCodes.Status400BadRequest);
    // add Teacher is already assigned to this class.
    public static readonly Error TeacherAlreadyAssignedToClassError =
        new("teacher.AlreadyAssignedToClass", "Teacher is already assigned to this class", StatusCodes.Status400BadRequest);

    public static readonly Error TeacherDoesNotTeachCourseError =
        new("teacher.DoesNotTeachCourse", "Teacher does not teach the specified course", StatusCodes.Status400BadRequest);

    public static readonly Error CourseNotInPlanError =
        new("course.NotInPlan", "Course is not available in the specified plan", StatusCodes.Status400BadRequest);


}
