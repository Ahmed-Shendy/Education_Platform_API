

namespace Education_Platform.Errors;

public static class StudentErrors
{
   
    public static readonly Error StudentNotFound =
       new("student.NotFound", "No student was found", StatusCodes.Status404NotFound);
    //null reference error
    public static readonly Error StudentNullReferenceError =
        new("student.NullReference", "Student object is null", StatusCodes.Status400BadRequest);
    //Student not saved error
    public static readonly Error StudentNotSavedError =
        new("student.NotSaved", "Student could not be saved", StatusCodes.Status500InternalServerError);
    //Email must Unque
    public static readonly Error EmailUnque =
      new("User.EmailUnque", "Email must unique", StatusCodes.Status400BadRequest);
    //Student not found by id error
    public static readonly Error StudentNotFoundError =
        new("user.NotFoundById", "No user was found ", StatusCodes.Status404NotFound);
    // Delete student error
    public static readonly Error StudentDeleteError =
        new("user.DeleteError", "User could not be deleted", StatusCodes.Status500InternalServerError);
    
    public static readonly Error UserUpdateError =
        new("user.UpdateError", "User could not be updated", StatusCodes.Status500InternalServerError);
   
    public static readonly Error NoStudentsFoundInSchoolClass =
        new("student.NoStudentsFoundInSchoolClass", "No students found in the specified school class", StatusCodes.Status404NotFound);
    // add InvalidStage error

    public static readonly Error InvalidStage =
    new("student.InvalidStage", "The specified stage is invalid or not available", StatusCodes.Status400BadRequest);

    // add InvalidStudyLevel

    public static readonly Error InvalidStudyLevel =
    new("student.InvalidStudyLevel", "The specified study level is invalid or not available", StatusCodes.Status400BadRequest);

    public static readonly Error InvalidGrade =
    new("student.InvalidGrade", "The specified grade is invalid", StatusCodes.Status400BadRequest);

    // Add StudentNotPayed
    public static readonly Error StudentNotpayed =
        new("student.NotPayed", "Student has not paid the required fees", StatusCodes.Status403Forbidden);
    // add StudentNotEnrolledInOnlinePlan

    public static readonly Error StudentNotEnrolledInOnlinePlan =
    new("student.NotEnrolledInOnlinePlan", "Student is not enrolled in the required online plan", StatusCodes.Status403Forbidden);

    public static readonly Error StudentAlreadyEnrolledInThisCourse =
        new("student.AlreadyEnrolledInThisCourse", "Student is already enrolled in this course", StatusCodes.Status400BadRequest);
    // add nostudentsend
    public static readonly Error NoStudentsFoundInSchoolEnd =
        new("student.NoStudentsFoundInSchoolEnd", "No students found in the specified school end", StatusCodes.Status404NotFound);
    // add StudentAlreadyEnrolledInPlanError
    public static readonly Error StudentAlreadyEnrolledInPlanError =
        new("student.AlreadyEnrolledInPlan", "Student is already enrolled in a plan", StatusCodes.Status400BadRequest);
    // add StudentStudyLevelNotFoundError
    public static readonly Error StudentStudyLevelNotFoundError =
        new("student.StudyLevelNotFound", "Student's study level not found", StatusCodes.Status404NotFound);

    // add StudentSemesterNotFoundError
    public static readonly Error StudentSemesterNotFoundError =
        new("student.SemesterNotFound", "Student's semester not found", StatusCodes.Status404NotFound);
    // add StudentAlreadyEnrolledInAnotherPlanError
    //public static readonly Error StudentAlreadyEnrolledInAnotherPlanError =
    //    new("student.AlreadyEnrolledInAnotherPlan", "هذا الطالب قام بتسجيل من قبل في خطه غير هذه ", StatusCodes.Status400BadRequest);


}
