using Education_Platform.Entity.Plans;

namespace Education_Platform.Services.IServices;

public interface ISubscriptionServices
{
    Task<Result<List<PlanDetails>>> GetPlanDetailsAsync(int planId , CancellationToken cancellationToken = default);
    Task<Result<ReturnPrice>> GetStudentPlanPriceAsync(GetPlanPrice request, CancellationToken cancellationToken = default);
    Task<Result<bool>> EnrollStudentInPlanAsync(EnrollStudentInPlan request, CancellationToken cancellationToken = default);
}