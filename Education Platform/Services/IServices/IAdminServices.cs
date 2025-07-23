using Education_Platform.Entity.Admin;
using Education_Platform.Entity.Student;

namespace Education_Platform.Services.IServices;

public interface IAdminServices
{
    Task<Result<bool>> CreateAdminAsync(CreateAdmin request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateAdminAsync(UpdateAdmin request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAdminAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateAcademicYearAsync(CreateAcademicYear request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreatePlanAsync(CreatePlan createPlan, CancellationToken cancellationToken = default);
    
    
    //****** 1

    Task<Result<bool>> CreateStageAsync(CreateStage request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateStudyLevelAsync(CreateStudyLevel request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreatePlan_LevelsAsync(CreatePlan_Levels request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdatePlan_LevelsAsync(UpdatePlan_Levels request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateSchoolClassAsync(CreateSchoolClass request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateSchoolClassAsync(UpdateSchoolClass request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteSchoolClassAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateCourseAsync(CreateCourse request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateCourseAsync(UpdateCourse request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddCourseToPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCourseFromPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCourseAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddExamAsync(CreateExam request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateExamAsync(UpdateExam request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteExamAsync(int id, CancellationToken cancellationToken = default);

    // ****** 2
    Task<Result<bool>> AddTeacherToStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default);
    //  Task<Result<bool>> RemoveTeacherFromStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddTeacherToSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddTeacherToCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddLecToScheduleAsync(AddScheduleLec request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateLecToScheduleAsync(UpdateScheduleLec request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteLecToScheduleAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateScheduleAsync(CreateSchedule request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateScheduleAsync(UpdateSchedule request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteScheduleAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateJobDiscountAsync(CreateJobDiscount request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateJobDiscountAsync(UpdateJobDiscount request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteJobDiscountAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateDiscountCodeAsync(CreateDiscountCode request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateDiscountCodeAsync(UpdateDiscountCode request, CancellationToken cancellationToken = default);
    Task<Result<bool>> ToggleDiscountCodeStatusAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteDiscountCodeAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddStudentToSchoolClassAsync(int studentId, int schoolClassId, CancellationToken cancellationToken = default);
    Task<Result<bool>> RemoveStudentFromSchoolClassAsync(int studentId, CancellationToken cancellationToken = default);


    // ****** 3
    Task<Result<ImportResult>> ImportStudentsFromExcel(IFormFile file, CancellationToken cancellationToken = default);

    Task<Result<FileUploadResult>> UploadStudentFiles(List<IFormFile> files);

}
