using Education_Platform.Entity.Teacher;

namespace Education_Platform.Services.IServices;

public interface ITeacherServices
{
    Task<Result<bool>> CreateTeacherAsync(CreateTeacher request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateTeacherAsync(UpdateTeacher request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddTeacherToSchoolClassAsync(int teacherId, int schoolClassId, CancellationToken cancellationToken = default);
}
