namespace Education_Platform.Errors;

// add ContactUsErrors
public class ContactUsErrors
{
    public static readonly Error ContactUsNotFoundError =
        new("contact_us.NotFound", "No contact us entry was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error ContactUsDeleteError =
        new("contact_us.DeleteError", "Contact us entry could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error ContactUsUpdateError =
        new("contact_us.UpdateError", "Contact us entry could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error ContactUsCreationError =
        new("contact_us.CreationError", "Contact us entry could not be created", StatusCodes.Status500InternalServerError);
    public static readonly Error ContactUsAlreadyExistsError =
        new("contact_us.AlreadyExists", "Contact us entry already exists", StatusCodes.Status400BadRequest);
    // add ContactUsAlreadySolvedError
    public static readonly Error ContactUsAlreadySolvedError =
        new("contact_us.AlreadySolved", "Contact us entry has already been solved", StatusCodes.Status400BadRequest);
}