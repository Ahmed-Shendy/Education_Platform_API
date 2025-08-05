using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Services.IServices;

public interface ICourseServices
{
    Task<Result<bool>> CreateCourseAsync(CreateCourse request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateCourseAsync(UpdateCourse request, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddCourseToPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCourseFromPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCourseAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<displayCourseDetail>> GetCourseDetail(int courseId, int lec, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCourseDetailAsync(int CourseId, int Lec, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default);

    Task<Result<bool>> CreateCourseDetailAsync(AddCourseDetail request, CancellationToken cancellationToken = default);

    Task<Result<FileStreamResult>> GetVideoStream(int CourseId, int Lec, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateCourseDetailAsync(AddCourseDetail request, CancellationToken cancellationToken = default);

    Task<List<Display_Course>> GetCoursesByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default);
    Task<List<Display_Courses>> GetCoursesByPlanIdAsync(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default);
}
