namespace Education_Platform.Errors;

// Add DiscountCodeErrors
public class DiscountCodeErrors
{
    public static readonly Error DiscountCodeNotFoundError =
        new("discount_code.NotFound", "No discount code was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error DiscountCodeDeleteError =
        new("discount_code.DeleteError", "Discount code could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error DiscountCodeUpdateError =
        new("discount_code.UpdateError", "Discount code could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error DiscountCodeCreationError =
        new("discount_code.CreationError", "Discount code could not be created", StatusCodes.Status500InternalServerError);
    public static readonly Error DiscountCodeAlreadyExistsError =
        new("discount_code.AlreadyExists", "Discount code already exists", StatusCodes.Status400BadRequest);
}