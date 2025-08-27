using Education_Platform.Abstractions;
using Education_Platform.Entity.ContactUs;
using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Plans;
using Education_Platform.Entity.Student;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]

public class StudentController(IstudentServices istudentServices ,
    IAdminServices adminServices ,
    ICourseServices courseServices) : ControllerBase
{
    private readonly IstudentServices istudentServices = istudentServices;
    private readonly IAdminServices adminServices = adminServices;
    private readonly ICourseServices courseServices = courseServices;

    [HttpPut("Update-student")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateStudent([FromForm] UpdateStudent student)
    {
        var result = await istudentServices.UpdateStudentAsync(student, cancellationToken: default);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
   
    // add StudentInfoAsync
    [HttpGet("student-info/{studnetId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> StudentInfo(int studnetId, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.StudentInfoAsync(studnetId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    // GetStudentProfileAsync
    [HttpGet("student-profile/{id:int}")]
    [ProducesResponseType(typeof(StudentProfile), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentProfile(int id, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.GetStudentProfileAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EnrollStudentInCourseAsync
    [HttpPost("enroll-student-course-online-Plan/{studentId:int}/{courseId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> EnrollStudentInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.EnrollStudentInCourseAsync(studentId, courseId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EnrollStudentInCourseOnlineAsync
    [HttpPost("enroll-student-Course-online")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> EnrollStudentInCourseOnlineAsync(EnrollStudentInCourse enrollStudentInCourse, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.EnrollStudentInCourseOnlineAsync(enrollStudentInCourse , cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EnrollStudentInCourseOfflineAsync
    [HttpPost("enroll-student-Course-offline")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> EnrollStudentInCourseOfflineAsync(EnrollStudentInCourseOffline enrollStudentInCourse, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.EnrollStudentInCourseOfflineAsync(enrollStudentInCourse, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [ProducesResponseType(typeof(StudentInfoDto), StatusCodes.Status200OK)]
    [HttpGet("get-all-courses-by-student-id/{studentId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetCoursesByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetAllCoursestByStudentIdAsync(studentId, cancellationToken);
        return Ok(result);
    }
    // use StudentCoursesNowAsync
    [HttpGet("student-courses-now/{studentId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> StudentCoursesNowAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.StudentCoursesNowAsync(studentId, cancellationToken);
        return Ok(result);
    }
    // use GetClassScheduleAsync
    [ProducesResponseType(typeof(classSchedule), StatusCodes.Status200OK)]
    [HttpGet("class-schedule/{studyLevelId:int}/{semesterId:int}")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetClassScheduleAsync(int studyLevelId, int semesterId, [FromQuery] int? YearId = null, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetClassScheduleAsync(studyLevelId, semesterId, YearId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetStudentSchedule
    //[HttpGet("student-courses-schedule/{studentId:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetStudentSchedule(int studentId, [FromQuery] DateOnly? date = null, CancellationToken cancellationToken = default)
    //{
    //    var result = await istudentServices.GetStudentSchedule(studentId, date);
    //    return Ok(result);
    //}
    // use GetStudentScheduleAsync
    [HttpGet("student-courses-schedule/{studyLevelId:int}/{semesterId:int}/{studentId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentScheduleAsync(int studyLevelId, int semesterId, int studentId, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.GetStudentScheduleAsync(studyLevelId, semesterId, studentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetStudentStudyLevelAndSemesterAsync
    [HttpGet("student-studyLevel-semester/{studentId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentStudyLevelAndSemesterAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.GetStudentStudyLevelAndSemesterAsync(studentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
