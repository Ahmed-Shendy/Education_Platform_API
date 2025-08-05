namespace Education_Platform.Errors;

// Add plan_Levels errors
public class PlanLevelsErrors
{
    public static readonly Error PlanLevelsNotFoundError =
        new("plan_levels.NotFound", "No plan levels were found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error PlanLevelsDeleteError =
        new("plan_levels.DeleteError", "Plan levels could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error PlanLevelsUpdateError =
        new("plan_levels.UpdateError", "Plan levels could not be updated", StatusCodes.Status500InternalServerError);
    // add PlanLevelsAlreadyExistsError
    public static readonly Error PlanLevelsAlreadyExistsError =
        new("plan_levels.AlreadyExists", "Plan levels already exist for the specified criteria", StatusCodes.Status400BadRequest);

}
