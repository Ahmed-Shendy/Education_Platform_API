namespace Education_Platform.Errors;

public class UserErrors
{

    public static readonly Error UserNotFoundError =
        new("user.NotFound", "No user was found with the provided ID", StatusCodes.Status404NotFound);
    

    public static readonly Error UserDeleteError =
        new("user.DeleteError", "User could not be deleted", StatusCodes.Status500InternalServerError);

    //null reference error
    public static readonly Error userNullReferenceError =
        new("user.NullReference", "user object is null", StatusCodes.Status400BadRequest);
    //Student not saved error
    public static readonly Error NotSavedError =
        new("user.NotSaved", "user could not be saved", StatusCodes.Status500InternalServerError);
    //Email must Unque
    public static readonly Error EmailUnque =
      new("User.EmailUnque", "Email must unique", StatusCodes.Status400BadRequest);
  
    public static readonly Error NotDeletedError =
        new("user.DeleteError", "User could not be deleted", StatusCodes.Status500InternalServerError);

    public static readonly Error UserUpdateError =
        new("user.UpdateError", "User could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error PhotoUploadError =
        new("user.PhotoUploadError", "Error uploading photo", StatusCodes.Status500InternalServerError);

    public static readonly Error SSNUniqueError =
        new("user.SSNUniqueError", "SSN must be unique", StatusCodes.Status400BadRequest);
 
    public static readonly Error PasswordUpdateFailed =
        new("user.PasswordUpdateFailed", "Password could not be updated", StatusCodes.Status500InternalServerError);

    public static readonly Error UserCreationFailed =
        new("user.CreationFailed", "User could not be created", StatusCodes.Status500InternalServerError);

    public static readonly Error LookUser =
     new("User.LookUser", "Looked user For 5 Minutes", StatusCodes.Status400BadRequest);


    public static readonly Error InvalidToken =
       new("User.InvalidToken", "Token is not Right", StatusCodes.Status404NotFound);

    public static readonly Error EmailNotConfirmed =
       new("User.EmailNotConfirmed", "your Email Not Confirmed From Admin", StatusCodes.Status404NotFound);
}


// Add plan_Levels errors
public class PlanLevelsErrors
{
    public static readonly Error PlanLevelsNotFoundError =
        new("plan_levels.NotFound", "No plan levels were found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error PlanLevelsDeleteError =
        new("plan_levels.DeleteError", "Plan levels could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error PlanLevelsUpdateError =
        new("plan_levels.UpdateError", "Plan levels could not be updated", StatusCodes.Status500InternalServerError);
}

// SchoolClassErrors
public class SchoolClassErrors
{
    public static readonly Error SchoolClassNotFoundError =
        new("school_class.NotFound", "No school class was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error SchoolClassDeleteError =
        new("school_class.DeleteError", "School class could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error SchoolClassUpdateError =
        new("school_class.UpdateError", "School class could not be updated", StatusCodes.Status500InternalServerError);
   
    public static readonly Error NoSchoolClassesFoundError =
        new("school_class.NoClassesFound", "No school classes were found", StatusCodes.Status404NotFound);
}
// CourseErrors
public class CourseErrors
{
    public static readonly Error CourseNotFoundError =
        new("course.NotFound", "No course was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error CourseDeleteError =
        new("course.DeleteError", "Course could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error CourseUpdateError =
        new("course.UpdateError", "Course could not be updated", StatusCodes.Status500InternalServerError);
}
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
// Add StudyLevelErrors
public class StudyLevelErrors
{
    public static readonly Error StudyLevelNotFoundError =
        new("study_level.NotFound", "No study level was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error StudyLevelDeleteError =
        new("study_level.DeleteError", "Study level could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error StudyLevelUpdateError =
        new("study_level.UpdateError", "Study level could not be updated", StatusCodes.Status500InternalServerError);
}
// Add SemesterErrors
public class SemesterErrors
{
    public static readonly Error SemesterNotFoundError =
        new("semester.NotFound", "No semester was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error SemesterDeleteError =
        new("semester.DeleteError", "Semester could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error SemesterUpdateError =
        new("semester.UpdateError", "Semester could not be updated", StatusCodes.Status500InternalServerError);
}
// add AcademicScheduleErrors
public class AcademicScheduleErrors
{
    public static readonly Error AcademicScheduleNotFoundError =
        new("academic_schedule.NotFound", "No academic schedule was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error AcademicScheduleDeleteError =
        new("academic_schedule.DeleteError", "Academic schedule could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error AcademicScheduleUpdateError =
        new("academic_schedule.UpdateError", "Academic schedule could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error AcademicScheduleCreationError =
        new("academic_schedule.CreationError", "Academic schedule could not be created", StatusCodes.Status500InternalServerError);


    public static readonly Error AcademicScheduleAlreadyExistsError =
        new("academic_schedule.AlreadyExists", "Academic schedule already exists for the specified semester", StatusCodes.Status400BadRequest);
    // InvalidScheduleTimeError
    public static readonly Error InvalidScheduleTimeError =
        new("academic_schedule.InvalidScheduleTime", "The schedule time is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);

    // InvalidScheduleDateError
    public static readonly Error InvalidScheduleDateError =
        new("academic_schedule.InvalidScheduleDate", "The schedule date is invalid or overlaps with existing schedules", StatusCodes.Status400BadRequest);

}

// add JobDiscountErrors
public class JobDiscountErrors
{
    public static readonly Error JobDiscountNotFoundError =
        new("job_discount.NotFound", "No job discount was found with the provided ID", StatusCodes.Status404NotFound);
    public static readonly Error JobDiscountDeleteError =
        new("job_discount.DeleteError", "Job discount could not be deleted", StatusCodes.Status500InternalServerError);
    public static readonly Error JobDiscountUpdateError =
        new("job_discount.UpdateError", "Job discount could not be updated", StatusCodes.Status500InternalServerError);
    public static readonly Error JobDiscountCreationError =
        new("job_discount.CreationError", "Job discount could not be created", StatusCodes.Status500InternalServerError);
}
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