using Education_Platform.Entity.Student;

namespace Education_Platform.Services.IServices;

public interface IstudentServices
{

    Task<Result<bool>> CreateStudentAsync(CreateStudent request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateStudentForDisabledAsync(CreateStudentForDisabled request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateStudentAsync(UpdateStudent request, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteStudentAsync(int StudentId, int parentId, CancellationToken cancellationToken = default);
    Task<Result<StudentInfo>> StudentInfoAsync(int studnetId, CancellationToken cancellationToken = default);
}
