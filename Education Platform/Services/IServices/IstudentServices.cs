using Education_Platform.Entity.Student;

namespace Education_Platform.Services.IServices;

public interface IstudentServices
{

    Task<Result<bool>> CreateStudentAsync(CreateStudent request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateStudentForDisabledAsync(CreateStudentForDisabled request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateStudentAsync(UpdateStudent request, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteStudentAsync(int StudentId, int parentId, CancellationToken cancellationToken = default);
    Task<Result<StudentInfo>> StudentInfoAsync(int studnetId, CancellationToken cancellationToken = default);

    Task<Result<bool>> UpdateStudentApplicationAsync(updateStudentApplicationForm request, CancellationToken cancellationToken = default);
    Task<Result<List<StudentApplication>>> GetStudentApplicationAsync(int parentId, CancellationToken cancellationToken = default);
    Task<Result<StudentApplicationForm>> GetStudentApplicationFormByIdAsync(int studentId, int parentId, CancellationToken cancellationToken = default);
    Task<Result<StudentProfile>> GetStudentProfileAsync(int studentId, CancellationToken cancellationToken = default);
    Task<Result<classSchedule>> GetStudentScheduleAsync(int studyLevelId, int semesterId, int studentId, CancellationToken cancellationToken = default);

    Task<Result<StudyLevelAndSemesterDto>> GetStudentStudyLevelAndSemesterAsync(int studentId, CancellationToken cancellationToken = default);

}
