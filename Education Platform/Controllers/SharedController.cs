using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SharedController(ISharedServices services) : ControllerBase
{
    private readonly ISharedServices services = services;

    [HttpGet("Stages")]
    public async Task<IActionResult> GetAllStages()
    {
        var countries = await services.GetAllStagesAsync();
        return Ok(countries);
    }
   
    // add GetAllSemestersAsync
    [HttpGet("Semesters")]
    public async Task<IActionResult> GetAllSemesters()
    {
        var semesters = await services.GetAllSemestersAsync();
        return Ok(semesters);
    }
    // add GetAllAcademicYearsAsync
    [HttpGet("AcademicYears")]
    public async Task<IActionResult> GetAllAcademicYears(CancellationToken cancellationToken = default)
    {
        var academicYears = await services.GetAllAcademicYearsAsync(cancellationToken);
        return Ok(academicYears);
    }
    // add GetAllStudyLevelsAsync
    [HttpGet("StudyLevels")]
    public async Task<IActionResult> GetAllStudyLevels(CancellationToken cancellationToken = default)
    {
        var studyLevels = await services.GetAllStudyLevelsAsync();
        return Ok(studyLevels);
    }
    // add GetAllPlansAsync
    [HttpGet("Plans")]
    public async Task<IActionResult> GetAllPlans(CancellationToken cancellationToken = default)
    {
        var plans = await services.GetAllPlansAsync();
        return Ok(plans);
    }
    // add GetSchoolClassesByStudyLevelAsync
    [HttpGet("Classes-StudyLevel/{studyLevelId}")]
    public async Task<IActionResult> GetSchoolClassesByStudyLevel(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetSchoolClassesByStudyLevelAsync(studyLevelId, cancellationToken);
        return Ok(result);
    }
    // add GetTeachersByNameAsync
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("TeachersByName/{name}")]
    public async Task<IActionResult> GetTeachersByName(string name, CancellationToken cancellationToken = default)
    {
        var result = await services.GetTeachersByNameAsync(name, cancellationToken);
        return Ok(result);
    }
    // add GetTeachersBySchoolClassIdAsync
    [HttpGet("Teachers/{name}/{schoolClassId}")]
    public async Task<IActionResult> GetTeachersBySchoolClassId(string name, int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetTeachersByClassIdAndNameAsync(name, schoolClassId, cancellationToken);
        return Ok(result);
    }
    // add GetTeachersByClassIdAsync
    [HttpGet("Teachers-Class/{schoolClassId}")]
    public async Task<IActionResult> GetTeachersByClassId(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetTeachersByClassIdAsync(schoolClassId, cancellationToken);
        return Ok(result);
    }
    // add GetTeachersByStudyLevelAsync
    [HttpGet("Teachers-StudyLevel/{studyLevelId}")]
    public async Task<IActionResult> GetTeachersByStudyLevel(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetTeachersByStudyLevelAsync(studyLevelId, cancellationToken);
        return Ok(result);
    }
    // add GetTeachersByCourseIdAsync
    [HttpGet("Teachers-Course/{courseId}")]
    public async Task<IActionResult> GetTeachersByCourseId(int courseId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetTeachersByCourseIdAsync(courseId, cancellationToken);
        return Ok(result);
    }
   
    // add GetStudentsByNameAsync
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("StudentsBy-name/{name}")]
    public async Task<IActionResult> GetStudentsByName(string name, CancellationToken cancellationToken = default)
    {
        var result = await services.GetStudentsByNameAsync(name, cancellationToken);
        return Ok(result);
    }
    // add GetStudentsBySchoolClassIdAsync
    [HttpGet("Students-Class/{schoolClassId}")]
    public async Task<IActionResult> GetStudentsBySchoolClassId(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetStudentsBySchoolClassIdAsync(schoolClassId, cancellationToken);
        return Ok(result);
    }
    // add GetAllJobDiscountsName
    [HttpGet("Job-Discounts")]
    public async Task<IActionResult> GetAllJobDiscounts(CancellationToken cancellationToken = default)
    {
        var result = await services.GetAllJobDiscountsName(cancellationToken);
        return Ok(result);
    }
    // add GetCoursesBySchoolClassIdAsync
    [HttpGet("Courses-Class/{schoolClassId}")]
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetCoursesBySchoolClassId(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetCoursesBySchoolClassIdAsync(schoolClassId, cancellationToken);
        return Ok(result);
    }
    // use GetCoursesByStudyLevelAndSemesterAsync
    [HttpGet("Active-Courses-StudyLevel-Semester/{studyLevelId}/{semesterId}")]
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetCoursesByStudyLevelAndSemester(int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        var result = await services.GetCoursesByStudyLevelAndSemesterAsync(studyLevelId, semesterId, cancellationToken);
        return Ok(result);
    }
    // use GetAllScheduleTimesAsync
    [HttpGet("Schedule-Times")]
    public async Task<IActionResult> GetAllScheduleTimes(CancellationToken cancellationToken = default)
    {
        var result = await services.GetAllScheduleTimesAsync(cancellationToken);
        return Ok(result);
    }

}
