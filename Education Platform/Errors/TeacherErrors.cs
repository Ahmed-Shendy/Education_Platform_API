namespace Education_Platform.Errors;

public class TeacherErrors
{
    // teacher not found error
    public static readonly Error TeacherNotFoundError =
        new("teacher.NotFound", "No teacher was found with this course ", StatusCodes.Status404NotFound);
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
    // add TeacherWasDeletedFoundError
    public static readonly Error TeacherWasDeletedFoundError =
        new("teacher.WasDeleted", "Teacher was deleted and cannot perform this operation", StatusCodes.Status400BadRequest);
    // add TeacherAssignedToStudyLevelError
    public static readonly Error TeacherAssignedToStudyLevelError =
        new("teacher.AssignedToStudyLevel", "Teacher is assigned to a study level ", StatusCodes.Status400BadRequest);
    // add TeacherAssignToCourseError
    public static readonly Error TeacherAssignToCourseError =
        new("teacher.AssignToCourse", "Teacher cannot be assigned to this course", StatusCodes.Status400BadRequest);
    // add TeacherDeleteFromCourseError
    public static readonly Error TeacherDeleteFromCourseError =
        new("teacher.DeleteFromCourse", "Teacher cannot be removed from this course", StatusCodes.Status400BadRequest);

    // add LectureLinkNotFoundError
    public static readonly Error LectureLinkNotFoundError =
        new("lectureLink.NotFound", "No lecture link was found with this id", StatusCodes.Status404NotFound);
    // add TeacherNotFoundError
    public static readonly Error TeacherEmailAlreadyExistsError =
        new("teacher.EmailAlreadyExists", "A teacher with this email already exists", StatusCodes.Status400BadRequest);


}
