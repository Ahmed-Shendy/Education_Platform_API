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
    // add StudentAlreadyEnrolledInCourse
    public static readonly Error StudentAlreadyEnrolledInCourse =
    new("course.StudentAlreadyEnrolled", "Student is already enrolled in this course", StatusCodes.Status400BadRequest);
    // add CourseNotInStudentPlan
    public static readonly Error CourseNotInStudentPlan =
        new("course.CourseNotInStudentPlan", "This course is not included in the student's plan", StatusCodes.Status403Forbidden);
    // add CourseNotInStudentStudyLevel
    public static readonly Error CourseNotInStudentStudyLevel =
        new("course.CourseNotInStudentStudyLevel", "This course is not included in the student's study level", StatusCodes.Status403Forbidden);
    // add StudentnotEnrolledInCourse
    public static readonly Error StudentNotEnrolledInCourse =
        new("course.StudentNotEnrolled", "Student is not enrolled in this course", StatusCodes.Status403Forbidden);
    // add LectureAlreadyExistsInThisClassError
    public static readonly Error LectureAlreadyExistsInThisClassError =
        new("course.LectureAlreadyExistsInThisClass", "Lecture already exists in this class", StatusCodes.Status400BadRequest);
    // add NoAcademicYearActiveError
    public static readonly Error NoAcademicYearActiveError =
        new("course.NoAcademicYearActive", "There is no active academic year", StatusCodes.Status400BadRequest);

    public static readonly Error StudentNotPayed =
        new("course.StudentNotPayed", "Student has not paid for this course", StatusCodes.Status403Forbidden);
    
    public static readonly Error CourseWithLectureAlreadyExistsError =
        new("course.CourseWithLectureAlreadyExists", "Course with this lecture already exists", StatusCodes.Status400BadRequest);




    public static readonly Error CourseMustBeInOfflinePlanError =
        new("course.CourseMustBeInOfflinePlan", "Course must be in the offline plan", StatusCodes.Status403Forbidden);
}
