using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;

namespace Education_Platform.Services.IServices;

public interface IParentServices
{
    Task<Result<bool>> CreateParentAsync(CreateParent request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateParentAsync(UpdateParent request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteParentAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ParentInfo>> GetParentInfoAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result<ParentProfile>> ParentProfileAsync(int parentId, CancellationToken cancellationToken = default);
    Task<Result> UploadParentProofEmploymentAsync(uploadParentFile uploadParentFile, CancellationToken cancellationToken = default);

    Task<Result<List<ParentStudent>>> GetParentChildrenAsync(int parentId, CancellationToken cancellationToken = default);


    Task<Result<bool>> CreateStudentApplyAsync(StudentApplyDTO request, CancellationToken cancellationToken = default);



}
