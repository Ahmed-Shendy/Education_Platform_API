namespace Education_Platform.Errors;

// add AcademicScheduleErrors
public class AcademicScheduleErrors
{
    public static readonly Error AcademicScheduleNotFoundError =
        new("academic_schedule.NotFound", "No academic schedule was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error AcademicScheduleDeleteError =
        new("academic_schedule.DeleteError", "Academic schedule could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error AcademicScheduleUpdateError =
        new("academic_schedule.UpdateError", "Academic schedule could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error AcademicScheduleCreationError =
        new("academic_schedule.CreationError", "Academic schedule could not be created", StatusCodes.Status500InternalServerError);


    public static readonly Error AcademicScheduleAlreadyExistsError =
        new("academic_schedule.AlreadyExists", "Academic schedule already exists for the specified semester", StatusCodes.Status400BadRequest);
    // InvalidScheduleTimeError
    public static readonly Error InvalidScheduleTimeError =
        new("academic_schedule.InvalidScheduleTime", "The schedule time is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);

    // InvalidScheduleDateError
    public static readonly Error InvalidScheduleDateError =
        new("academic_schedule.InvalidScheduleDate", "The schedule date is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);

}

//add UploadErrors
public class UploadErrors
{
    public static readonly Error FileUploadError =
        new("upload.FileUploadError", "File upload failed", StatusCodes.Status500InternalServerError);
    public static readonly Error FileNotFoundError =
        new("upload.FileNotFoundError", "File not found", StatusCodes.Status404NotFound);
    public static readonly Error InvalidFileTypeError =
        new("upload.InvalidFileTypeError", "Invalid file type", StatusCodes.Status400BadRequest);
    public static readonly Error FileSizeExceededError =
        new("upload.FileSizeExceededError", "File size exceeds the allowed limit", StatusCodes.Status400BadRequest);
}
