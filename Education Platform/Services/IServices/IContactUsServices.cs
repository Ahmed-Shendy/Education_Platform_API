using Education_Platform.Entity.ContactUs;

namespace Education_Platform.Services.IServices;

public interface IContactUsServices
{

    Task<Result<bool>> AddProblemAsync(UserProblem request , string userid , CancellationToken cancellationToken = default);
    Task<Result<List<GetUserProblem>>> GetUserProblemsAsync(string userId , CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteProblemAsync(int Problemid, string userId , CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteProblemByAdminAsync(int Problemid , CancellationToken cancellationToken = default);
    Task<Result<List<GetUserProblemByAdmin>>> GetAllProblemsAsync(CancellationToken cancellationToken = default);
    Task<Result<List<GetUserProblemByAdmin>>> GetSolvedProblemsAsync(CancellationToken cancellationToken = default);
    Task<Result<bool>> ResolveProblemAsync(UserProblemResponse request, CancellationToken cancellationToken = default) ;

}
