using Education_Platform.Entity.Plans;

namespace Education_Platform.Services.IServices;

public interface ISubscriptionServices
{
    Task<Result<List<PlanDetails>>> GetOnlinPlanDetailsAsync(int planId , CancellationToken cancellationToken = default);
    Task<Result<ReturnPrice>> GetStudentPlanPriceAsync(GetPlanPrice request, CancellationToken cancellationToken = default);
    Task<Result<bool>> EnrollStudentInOnlinPlanAsync(EnrollStudentInPlan enrollStudentInPlan, CancellationToken cancellationToken = default);
}