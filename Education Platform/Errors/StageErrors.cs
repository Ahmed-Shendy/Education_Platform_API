namespace Education_Platform.Errors;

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
