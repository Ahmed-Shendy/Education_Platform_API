using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Plans;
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
    Task<Result<bool>> DeleteCourseDetailAsync(int CourseDetailId, CancellationToken cancellationToken = default);
    //Task<Result<bool>> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default);
    Task<Result<UpdateCourseInfo>> GetCourseForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateCourseDetailAsync(AddCourseDetail request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateCourseDetailAsync(UpdateCourseDetail request, CancellationToken cancellationToken = default);

   // Task<Result<FileStreamResult>> GetVideoStream(int CourseDetailId, CancellationToken cancellationToken = default);
  //  Task<Result<FileStreamResult>> GetOfflineCourseVideoStream(int CourseDetailId, int studentId, CancellationToken cancellationToken = default);
   // Task<Result<FileStreamResult>> GetCartoonVideoStream(int CourseId, int Lec, CancellationToken cancellationToken = default);

    Task<List<Display_Course>> GetCoursesByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default);

    Task<List<AllCoursesDto_StudyLevel_Semester_Course>> GetCoursesByPlanIdAsync(int planId, int studyLevelId, int semesterId, int AcademicYearId, CancellationToken cancellationToken = default);

    //  Task<List<Display_Courses>> GetCoursesByPlanIdAsync(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default);
    //Task<Result<bool>> AddCourseCartonVideoAsync(AddCartoVideo request, CancellationToken cancellationToken = default);
    //Task<Result<bool>> UpdateCourseCartonVideoAsync(AddCartoVideo request, CancellationToken cancellationToken = default);
    //Task<Result<bool>> DeleteCourseCartonVideoAsync(int CourseId, int Lec, CancellationToken cancellationToken = default);

    // ****** 
    Task<List<Display_Course>> GetCoursesNameToEnrollAsync(int studentId, int planId, CancellationToken cancellationToken = default);

    //Task<List<Display_CourseForStudent>> GetCoursesByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<Result<bool>> EnrollStudentInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
    Task<Result<Display_CourseForPlan>> GetCoursesDetailsToEnrollAsync(EnrollStudentInPlanCourse request, CancellationToken cancellationToken = default);
    Task<Result<bool>> EnrollStudentInCourseAsync(EnrollStudentInCourse request, CancellationToken cancellationToken = default);

    Task<StudentInfoDto> GetAllCoursestByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);

    Task<List<Display_CourseForStudent>> StudentCoursesNowAsync(int studentId, CancellationToken cancellationToken = default);
    Task<List<Display_CourseLecture>> GetCourseLecturesAsync(int courseId, CancellationToken cancellationToken = default);

    Task<List<Display_Course>> GetAnyCoursesNameAsync(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default);
    // ****** 
    Task<List<Display_CourseForTeacher>> GetCoursesByTeacherIdAsync(int courseid, CancellationToken cancellationToken = default);
    Task<Result<bool>> EnrollStudentInCourseOfflineAsync(EnrollStudentInCourseOffline request, CancellationToken cancellationToken = default);
    Task<Display_OfflineCourseLecture> GetCourseOfflineLecturesAsync(int courseId, int teacherId, CancellationToken cancellationToken = default);
    // Task<Result<CourseVideosDisplayDto>> GetAllLecturesAndCartoonVideosByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);

    Task<Result<int>> GetFirstLectureCourseDetailIdAsync(bool isprim, CancellationToken cancellationToken = default);


}
