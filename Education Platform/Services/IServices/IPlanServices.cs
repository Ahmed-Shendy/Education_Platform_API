using Education_Platform.Entity.Plans;
using Education_Platform.Entity.Shared;

namespace Education_Platform.Services.IServices;

public interface IPlanServices
{
    Task<Result<bool>> CreatePlanAsync(CreatePlan createPlan, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeletePlanAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdatePlanAsync(All_Plans request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeletePlanLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default);
    Task<Result<List<PlanDetails>>> GetPlanDetailsAsync(int planId, CancellationToken cancellationToken = default);
    Task<Result<List<OnlinCoursePlanDetails>>> GetOnlinCoursesPlanLevelsAsync(int planId, CancellationToken cancellationToken = default);
    Task<Result<PlanCourseDetails>> GetCoursesInStudyLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default);

}