using Education_Platform.Entity.Shared;
using Education_Platform.Entity.Teacher;

namespace Education_Platform.Services.IServices;

public interface ITeacherServices
{
    Task<Result<bool>> CreateTeacherAsync(CreateTeacher request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateTeacherAsync(UpdateTeacher request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddTeacherToSchoolClassAsync(int teacherId, int schoolClassId, int courseId, CancellationToken cancellationToken = default);
    Task<Result<TeacherProfile>> GetTeacherProfileAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<Result<List<TeacherCoursesRecourded>>> GetCoursesForTeacherInSchoolClassAsync(int teacherId, int schoolClassId, CancellationToken cancellationToken = default);
    Task<Result<List<ScheduleDayesTeacherDto>>> GetTeacherScheduleAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddLectureLinkAsync(StartLec request, CancellationToken cancellationToken = default);

    Task<List<TeacherCoursesInStudyLevel>> TeacherAllRecordedCourses(int teacherId, CancellationToken cancellationToken = default);

    Task<Result<List<Display_DeleteTeacher>>> GetAllDeletedTeachersAsync(CancellationToken cancellationToken = default);
    Task<Result<bool>> ActiveTeacherAsync(int TeacherId, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteLectureLinkAsync(int lecId, CancellationToken cancellationToken = default);


    Task<Result<bool>> StartLectureAsync(int lecId, CancellationToken cancellationToken = default);
    Task<Result<bool>> EndLectureAsync(int lecId, CancellationToken cancellationToken = default);
    Task<Result<List<TeacherClassesDto>>> GetTeacherClassesAndStudentsAsync(int teacherId, CancellationToken cancellationToken = default);



}
