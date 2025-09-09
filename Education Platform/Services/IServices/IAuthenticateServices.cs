using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;

namespace Education_Platform.Services.IServices;

public interface IAuthenticateServices
{
    Task<Result<UserRespones>> LoginAsync(userLogin userLogin, CancellationToken cancellationToken = default);
    Task<Result> LogoutAsync(UserLogout request , CancellationToken cancellationToken = default);
    Task<Result<UserRespones>> GetRefreshToken(UserRefreshToken request, CancellationToken cancellationToken = default);
    Task<Result> ForGetPassword(string Email, CancellationToken cancellationToken);
    Task<Result> GetCodeForResetPassword(string Email, string code, CancellationToken cancellationToken);
    Task<Result> ResetPassword(ResetPassword resetPasswordRequest, CancellationToken cancellationToken);

}
