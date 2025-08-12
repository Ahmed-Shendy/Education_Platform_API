namespace Education_Platform.Errors;

// SchoolClassErrors
public static class SchoolClassErrors
{
    public static readonly Error SchoolClassNotFoundError =
        new("school_class.NotFound", "No school class was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error SchoolClassDeleteError =
        new("school_class.DeleteError", "School class could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error SchoolClassUpdateError =
        new("school_class.UpdateError", "School class could not be updated", StatusCodes.Status500InternalServerError);
   
    public static readonly Error NoSchoolClassesFoundError =
        new("school_class.NoClassesFound", "No school classes were found", StatusCodes.Status404NotFound);

    // New error for when the school class capacity is full
    public static readonly Error SchoolClassCapacityWasFullError =
        new("school_class.CapacityFull", "The school class capacity is full", StatusCodes.Status400BadRequest);



}
