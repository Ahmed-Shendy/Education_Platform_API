using Education_Platform.Entity.User;

namespace Education_Platform.Services.IServices;

public interface IAuthenticateServices
{
    Task<Result<UserRespones>> LoginAsync(userLogin userLogin, CancellationToken cancellationToken = default);

    Task<Result<UserRespones>> GetRefreshToken(UserRefreshToken request, CancellationToken cancellationToken = default);
}
