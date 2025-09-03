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
    // add AcademicScheduleDayAlreadyExistsError
    public static readonly Error AcademicScheduleDayAlreadyExistsError =
        new("academic_schedule.DayAlreadyExists", "Academic schedule day already exists for the specified date", StatusCodes.Status400BadRequest);
    // add AcademicScheduleDayNotFoundError
    public static readonly Error AcademicScheduleDayNotFoundError =
        new("academic_schedule.DayNotFound", "No academic schedule day was found with the provided ID", StatusCodes.Status404NotFound);
    // add AcademicScheduleDayUpdateError
    public static readonly Error AcademicScheduleDayUpdateError =
        new("academic_schedule.DayUpdateError", "Academic schedule day could not be updated", StatusCodes.Status500InternalServerError);
    // add AcademicScheduleDayDeleteError
    public static readonly Error AcademicScheduleDayDeleteError =
        new("academic_schedule.DayDeleteError", "Academic schedule day could not be deleted", StatusCodes.Status500InternalServerError);

    // add AcademicScheduleLectureNotFoundError 
    public static readonly Error AcademicScheduleLectureNotFoundError =
        new("academic_schedule.LectureNotFound", "No academic schedule lecture was found with the provided ID", StatusCodes.Status404NotFound);



    public static readonly Error AcademicScheduleAlreadyExistsError =
        new("academic_schedule.AlreadyExists", "Academic schedule already exists for the specified semester", StatusCodes.Status400BadRequest);
    // InvalidScheduleTimeError
    public static readonly Error InvalidScheduleTimeError =
        new("academic_schedule.InvalidScheduleTime", "The schedule time is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);
    // add AcademicScheduleAlreadyActiveError
    public static readonly Error AcademicScheduleAlreadyActiveError =
        new("academic_schedule.AlreadyActive", "The Lectuer is already active for the specified", StatusCodes.Status400BadRequest);
    // InvalidScheduleDateError
    public static readonly Error InvalidScheduleDateError =
        new("academic_schedule.InvalidScheduleDate", "The schedule date is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);

}
