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
    // add AcademicScheduleAlreadyActiveError
    public static readonly Error AcademicScheduleAlreadyActiveError =
        new("academic_schedule.AlreadyActive", "The Lectuer is already active for the specified", StatusCodes.Status400BadRequest);
    // InvalidScheduleDateError
    public static readonly Error InvalidScheduleDateError =
        new("academic_schedule.InvalidScheduleDate", "The schedule date is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);

}
// add ai Errors
public class AiErrors
{
    public static readonly Error AiServiceUnavailableError =
        new("ai_service.Unavailable", "The AI service is currently unavailable", StatusCodes.Status503ServiceUnavailable);
    public static readonly Error AiServiceTimeoutError =
        new("ai_service.Timeout", "The AI service request timed out", StatusCodes.Status504GatewayTimeout);
    public static readonly Error AiServiceInvalidResponseError =
        new("ai_service.InvalidResponse", "The AI service returned an invalid response", StatusCodes.Status500InternalServerError);

    // add "Course not found."
    public static readonly Error CourseNotFoundError =
        new("course.NotFound", "The requested course was not found", StatusCodes.Status404NotFound);

    //BadRequest("No file selected or file is empty.");
    public static readonly Error NoFileSelectedOrEmptyError =
        new("file.NoFileSelectedOrEmpty", "No file selected or file is empty", StatusCodes.Status400BadRequest);
    // add sourceId is empty
    public static readonly Error SourceIdEmptyError =
        new("sourceId.Empty", "The sourceId is empty or invalid", StatusCodes.Status400BadRequest);


}

// add StageErrors
public class StageErrors
{
    public static readonly Error StageNotFoundError =
        new("stage.NotFound", "No stage was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error StageDeleteError =
        new("stage.DeleteError", "Stage could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error StageUpdateError =
        new("stage.UpdateError", "Stage could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error StageCreationError =
        new("stage.CreationError", "Stage could not be created", StatusCodes.Status500InternalServerError);
}
// add ParentErrors
public class ParentErrors
{
    public static readonly Error ParentNotFoundError =
        new("parent.NotFound", "No parent was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error ParentDeleteError =
        new("parent.DeleteError", "Parent could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error ParentUpdateError =
        new("parent.UpdateError", "Parent could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error ParentCreationError =
        new("parent.CreationError", "Parent could not be created", StatusCodes.Status500InternalServerError);

    public static readonly Error NoStudentsFoundError =
        new("parent.NoStudentsFound", "No students found for the given parent", StatusCodes.Status404NotFound);

    public static readonly Error StudentUpdateError =
        new("student.UpdateError", "Student could not be updated", StatusCodes.Status500InternalServerError);
    // add NoChildrenFoundError
    public static readonly Error NoChildrenFoundError =
        new("parent.NoChildrenFound", "No children found for the given parent", StatusCodes.Status404NotFound);
    // add ParentJobDiscountNotFoundError
    public static readonly Error ParentJobDiscountNotFoundError =
        new("parent.JobDiscountNotFound", "No job discount found for the given parent", StatusCodes.Status404NotFound);

    // add ParentElreadyHaveJobDiscountError
    public static readonly Error ParentAlreadyHaveJobDiscountError =
        new("parent.JobDiscountAlreadyExists", "Parent already has a job discount", StatusCodes.Status400BadRequest);
    // add JobDiscountNotFoundError

    public static readonly Error StudentNotFoundError =
        new("student.NotFound", "No student was found with the provided ID", StatusCodes.Status404NotFound);
}
