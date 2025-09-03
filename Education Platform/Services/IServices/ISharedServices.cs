using Education_Platform.Entity.Shared;
using Education_Platform.Models;

namespace Education_Platform.Services.IServices;

public interface ISharedServices
{
    Task<List<AllStage>> GetAllStagesAsync();
    Task<List<AllStage>> GetAllSemestersAsync();
    Task<List<All_Study_levels>> GetAllStudyLevelsAsync();
    Task<List<All_AcademicYears>> GetAllAcademicYearsAsync(CancellationToken cancellationToken = default);
    Task<List<All_Plans>> GetAllPlansAsync();
    Task<List<Display_School_Class>> GetSchoolClassesByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default);
    Task<List<Display_Teacher>> GetTeachersByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<Display_Teacher>> GetTeachersByClassIdAndNameAsync(string name, int schoolClassId, CancellationToken cancellationToken = default);
    Task<List<Display_Teacher>> GetTeachersByClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default);

    Task<List<Display_Teacher>> GetTeachersByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default);

    Task<List<Display_Teacher>> GetTeachersByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
    Task<List<Display_Teacher>> GetStudentsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<Display_Teacher>> GetStudentsBySchoolClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default);

    Task<List<Job_DiscountNames>> GetAllJobDiscountsName(CancellationToken cancellationToken = default);
    Task<List<Display_Course>> GetCoursesBySchoolClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default);

    Task<List<Display_Course>> GetCoursesByStudyLevelAndSemesterAsync(int studyLevelId, int semesterId, CancellationToken cancellationToken = default);

    Task<List<ScheduleTimeDTO>> GetAllScheduleTimesAsync(CancellationToken cancellationToken = default);

}
