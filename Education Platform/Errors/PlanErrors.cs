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
    // add PriceNotFoundError
    public static readonly Error PriceNotFoundError =
        new("plan.PriceNotFound", "No price was found for the provided plan", StatusCodes.Status404NotFound);
    // add OnlinePlanMustHaveScheduleTimeError
    public static readonly Error OnlinePlanMustHaveScheduleTimeError =
        new("plan.OnlinePlanMustHaveScheduleTime", "Online plans must have a schedule time defined", StatusCodes.Status400BadRequest);







    // add StudentNotEnrolledInPlanError
    public static readonly Error StudentNotEnrolledInPlanError =
        new("plan.StudentNotEnrolled", "The student is not enrolled in the specified plan", StatusCodes.Status403Forbidden);
    // add StudentNotEnrolledInPlanError
    public static readonly Error PlanCreationError =
        new("plan.CreationError", "Plan could not be created", StatusCodes.Status500InternalServerError);
    // add InvalidJobDiscountError
    public static readonly Error InvalidJobDiscountError =
        new("plan.InvalidJobDiscount", "The provided job discount is invalid or does not exist", StatusCodes.Status400BadRequest);
    // add DiscountCodeMaxUsesReachedError
    public static readonly Error DiscountCodeMaxUsesReachedError =
        new("plan.DiscountCodeMaxUsesReached", "The discount code has reached its maximum usage limit", StatusCodes.Status400BadRequest);
    // ADD studyLevelNotFound
    public static readonly Error StudyLevelNotFoundError =
        new("plan.StudyLevelNotFound", "The specified study level does not exist", StatusCodes.Status404NotFound);
    // add StudentAlreadyEnrolledInPlanError
    public static readonly Error StudentAlreadyEnrolledInPlanError =
        new("plan.StudentAlreadyEnrolled", "The student is already enrolled in the specified plan", StatusCodes.Status409Conflict);
    // add PlanMustBeOnlineCourseNotAnotherTypeError
    public static readonly Error PlanMustBeOnlineCourseNotAnotherTypeError =
        new("plan.MustBeOnlineCourse", "Plan must be an online course and not another type", StatusCodes.Status400BadRequest);
    // add PlanLevelNotFoundError
    public static readonly Error PlanLevelNotFoundError =
        new("plan.PlanLevelNotFound", "The specified plan level does not exist", StatusCodes.Status404NotFound);
    // add PlanLevelDeleteError
    public static readonly Error PlanLevelDeleteError =
        new("plan.PlanLevelDeleteError", "Plan level could not be deleted", StatusCodes.Status500InternalServerError);
    // add NoCoursesFoundForPlanError
    public static readonly Error NoCoursesFoundForPlanError =
        new("plan.NoCoursesFound", "No courses were found for the specified plan", StatusCodes.Status404NotFound);
    // add PlanMustBeOfflineNotAnotherTypeError
    public static readonly Error PlanMustBeOfflineNotAnotherTypeError =
        new("plan.MustBeOfflineCourse", "Plan must be an offline course and not another type", StatusCodes.Status400BadRequest);
    // add CourseAlreadyExistsInPlanError
    public static readonly Error CourseAlreadyExistsInPlanError =
        new("plan.CourseAlreadyExists", "The course already exists in the specified plan", StatusCodes.Status409Conflict);
    // add PlanMastToOnlineOrOafflineCourses
    public static readonly Error PlanMastToOnlineOrOafflineCoursesError =
        new("plan.PlanMastToOnlineOrOafflineCourses", "Plan must contain either online or offline courses", StatusCodes.Status400BadRequest);

}
