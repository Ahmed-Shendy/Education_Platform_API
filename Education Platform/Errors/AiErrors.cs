namespace Education_Platform.Errors;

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
