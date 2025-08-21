

namespace Education_Platform.Errors;

// add AcademicYearErrors
public static class AcademicYearErrors
{
    public static readonly Error StartDateGreaterThanEndDate =
    new Error("StartDateGreaterThanEndDate", "Start date must be less than end date", StatusCodes.Status400BadRequest);
    public static readonly Error AcademicYearAlreadyExists =
    new Error("AcademicYearAlreadyExists", "Academic year already exists", StatusCodes.Status400BadRequest);
    public static readonly Error AcademicYearNotFoundError =
    new Error("AcademicYearNotFoundError", "Academic year not found", StatusCodes.Status404NotFound);

    // add AcademicYearUpdateError
    public static readonly Error AcademicYearUpdateError =
        new Error("AcademicYearUpdateError", "Academic year could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error CourseAlreadyExistsInAcademicYear =
    new Error("CourseAlreadyExistsInAcademicYear", "Course already exists in the academic year", StatusCodes.Status400BadRequest);
    
    public static readonly Error CourseNotFoundError =
    new Error("CourseNotFoundError", "Course not found", StatusCodes.Status404NotFound);
    // add AcademicYearDeleteError
    public static readonly Error AcademicYearDeleteError =
        new Error("AcademicYearDeleteError", "Academic year could not be deleted", StatusCodes.Status500InternalServerError);

}
