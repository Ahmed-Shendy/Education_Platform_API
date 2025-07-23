

namespace Education_Platform.Errors;

// add ExamErrors.ExamNotSave
public static class ExamErrors
{
    public static readonly Error ExamNotSave =
    new Error("ExamNotSave", "Exam not saved", StatusCodes.Status400BadRequest);
    public static readonly Error ExamNotFoundError =
        new Error("Exam.NotFound", "No exam was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error ExamDeleteError =
        new Error("Exam.DeleteError", "Exam could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error ExamUpdateError =
        new Error("Exam.UpdateError", "Exam could not be updated", StatusCodes.Status500InternalServerError);
}

