using Education_Platform.Entity.Courses;
using Education_Platform.Migrations;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CourseController(ICourseServices courseServices) : ControllerBase
{
    private readonly ICourseServices courseServices = courseServices;

    [HttpPost("create-course-detail")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> CreateCourseDetailAsync([FromForm] AddCourseDetail request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.CreateCourseDetailAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("Update-CourseDetail")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateCourseDetailAsync([FromForm] AddCourseDetail request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.UpdateCourseDetailAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }



    [HttpDelete("Delete-CourseDetail")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> DeleteCourseDetailAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.DeleteCourseDetailAsync(CourseId, Lec, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCourseLecersAsync
    [HttpGet("course-Lec/{courseId:int}/{classId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetCourseDetailsLecAsync(int courseId, int classId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCourseLecersAsync(courseId, classId ,cancellationToken);
        return Ok(result);
    }

    [HttpGet("Get-CourseDetail")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetCourseDetailAsync(int courseId, int lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCourseDetail(courseId, lec, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


    [HttpGet("Get-CourseVideo")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetVideoStreamAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetVideoStream(CourseId, Lec, cancellationToken);
        return result.IsSuccess ? File(result.Value.FileStream, result.Value.ContentType)
            : result.ToProblem();
    }
    // add GetCartoonVideoStream
    [HttpGet("cartoon-video-stream/{CourseId:int}/{Lec:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetCartoonVideoStream(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCartoonVideoStream(CourseId, Lec, cancellationToken);
        return result.IsSuccess ? File(result.Value.FileStream, result.Value.ContentType) : result.ToProblem();
    }
    // add GetCoursesByStudyLevelAsync

    [HttpGet("Courses-StudyLevel/{studyLevelId}")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetCoursesByStudyLevel(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCoursesByStudyLevelAsync(studyLevelId, cancellationToken);
        return Ok(result);
    }
    // add GetCoursesByPlanId
    [HttpGet("Courses-Plan/{planId}/{studyLevelId}/{semesterId}")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetCoursesByPlanId(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCoursesByPlanIdAsync(planId, studyLevelId, semesterId, cancellationToken);
        return Ok(result);
    }
    // add AddCourseCartonVideoAsync
    [HttpPost("add-cartoon-video")]
    [Authorize(Roles = $"{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> AddCourseCartonVideoAsync([FromForm] AddCartoVideo request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.AddCourseCartonVideoAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    

    [HttpDelete("delete-cartoon-video/{CourseId:int}/{Lec:int}")]
    [Authorize(Roles = $"{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> DeleteCourseCartonVideoAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.DeleteCourseCartonVideoAsync(CourseId, Lec, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-cartoon-video")]
    [Authorize(Roles = $"{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateCourseCartonVideoAsync([FromForm] AddCartoVideo request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.UpdateCourseCartonVideoAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCoursesNameToEnrollAsync
    [HttpGet("courses-name-to-enroll/{studentId:int}/{semesterId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetCoursesNameToEnrollAsync(int studentId, int semesterId,  CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCoursesNameToEnrollAsync(studentId, semesterId , cancellationToken);
        return Ok(result);
    }
    // use GetCoursesByStudentIdAsync
    //[HttpGet("courses-by-student/{studentId:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetCoursesByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.StudentCoursesNowAsync(studentId, cancellationToken);
    //    return Ok(result);
    //}


}

