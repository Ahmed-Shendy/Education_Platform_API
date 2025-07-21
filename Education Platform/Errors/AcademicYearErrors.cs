

namespace Education_Platform.Errors;

// add AcademicYearErrors
public static class AcademicYearErrors
{
    public static readonly Error StartDateGreaterThanEndDate =
    new Error("StartDateGreaterThanEndDate", "Start date must be less than end date", StatusCodes.Status400BadRequest);
    public static readonly Error AcademicYearAlreadyExists =
    new Error("AcademicYearAlreadyExists", "Academic year already exists", StatusCodes.Status400BadRequest);
}
