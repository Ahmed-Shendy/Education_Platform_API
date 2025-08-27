namespace Education_Platform.Errors;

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
