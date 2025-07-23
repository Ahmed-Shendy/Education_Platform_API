namespace Education_Platform.Errors;

// Add PlanErrors
public class PlanErrors
{
    public static readonly Error PlanNotFoundError =
        new("plan.NotFound", "No plan was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error PlanDeleteError =
        new("plan.DeleteError", "Plan could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error PlanUpdateError =
        new("plan.UpdateError", "Plan could not be updated", StatusCodes.Status500InternalServerError);
}
