using Education_Platform.Entity.Parent;

namespace Education_Platform.Services.IServices;

public interface IParentServices
{
    Task<Result<bool>> CreateParentAsync(CreateParent request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateParentAsync(UpdateParent request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteParentAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ParentInfo>> GetParentInfoAsync(string userId, CancellationToken cancellationToken = default);
}
