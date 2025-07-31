namespace Education_Platform.Services.IServices;

public interface ISchool_ClassServices
{
    Task<Result<bool>> CreateSchoolClassAsync(CreateSchoolClass request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateSchoolClassAsync(UpdateSchoolClass request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteSchoolClassAsync(int id, CancellationToken cancellationToken = default);
}
