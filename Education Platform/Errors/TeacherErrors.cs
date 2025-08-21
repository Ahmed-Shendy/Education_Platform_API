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
    // add TeacherNotTeachingInThiscalssError
    public static readonly Error TeacherNotTeachingInThisClassError =
        new("teacher.NotTeachingInThisClass", "Teacher is not teaching in this class", StatusCodes.Status403Forbidden);
    // Add TeacherAlreadyAssignedThisCourseToClassError
    public static readonly Error TeacherAlreadyAssignedThisCourseToClassError =
        new("teacher.AlreadyAssignedThisCourseToClass", "Teacher is already assigned this course to this class", StatusCodes.Status400BadRequest);
    // add TeacherAlreadyAssignedToCourseError
    public static readonly Error TeacherAlreadyAssignedToCourseError =
        new("teacher.AlreadyAssignedToCourse", "Teacher is already assigned to this course", StatusCodes.Status400BadRequest);




}
