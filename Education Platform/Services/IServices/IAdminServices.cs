using Education_Platform.Entity.Admin;

namespace Education_Platform.Services.IServices;

public interface IAdminServices
{
    Task<Result<CreateAdmin>> CreateAdminAsync(CreateAdmin request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateAdminAsync(UpdateAdmin request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAdminAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateAcademicYearAsync(CreateAcademicYear request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreatePlanAsync(CreatePlan createPlan, CancellationToken cancellationToken = default);
    
    
    //******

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
}
