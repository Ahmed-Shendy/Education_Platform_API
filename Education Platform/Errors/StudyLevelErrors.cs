namespace Education_Platform.Errors;

// Add StudyLevelErrors
public class StudyLevelErrors
{
    public static readonly Error StudyLevelNotFoundError =
        new("study_level.NotFound", "No study level was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error StudyLevelDeleteError =
        new("study_level.DeleteError", "Study level could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error StudyLevelUpdateError =
        new("study_level.UpdateError", "Study level could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error StudyLevelCreateError =
        new("study_level.CreateError", "Study level could not be created", StatusCodes.Status500InternalServerError);
    // add NoStudyLevelsFoundError
    public static readonly Error NoStudyLevelsFoundError =
        new("study_level.NoStudyLevelsFound", "No study levels were found", StatusCodes.Status404NotFound);
    // add StudyLevelUpdateErrorBecauseClassCapacityLessThanCurrentStudents
    public static readonly Error StudyLevelUpdateErrorBecauseClassCapacityLessThanCurrentStudents =
        new("study_level.UpdateError.ClassCapacity", "Study level could not be updated because class capacity is less than current students", StatusCodes.Status400BadRequest);


}
