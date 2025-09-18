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
    public async Task<IActionResult> UpdateCourseDetailAsync([FromForm] UpdateCourseDetail request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.UpdateCourseDetailAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }



    [HttpDelete("Delete-CourseDetail/{CourseDetailId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> DeleteCourseDetailAsync(int CourseDetailId , CancellationToken cancellationToken = default)
    {
        var result = await courseServices.DeleteCourseDetailAsync(CourseDetailId , cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCourseLecturesAsync
    [HttpGet("course-Lectures/{courseId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetCourseDetailsLecAsync(int courseId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCourseLecturesAsync(courseId ,cancellationToken);
        return Ok(result);
    }

    //[HttpGet("Get-CourseDetail/{courseId}/{lec}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    //public async Task<IActionResult> GetCourseDetailAsync(int courseId, int lec, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetCourseDetail(courseId, lec, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}


    //[HttpGet("Get-CourseVideo/{CourseDetailId:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    //public async Task<IActionResult> GetVideoStreamAsync(int CourseDetailId , CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetVideoStream(CourseDetailId, cancellationToken);
    //    if (result.IsSuccess)
    //    {
    //        // منع التحميل بإضافة Content-Disposition
    //        Response.Headers.Append("Content-Disposition", "inline; filename=\"video.mp4\"");
    //        return File(result.Value.FileStream, result.Value.ContentType);
    //    }

    //    return result.ToProblem();
    //    //  return result.IsSuccess ? File(result.Value.FileStream, result.Value.ContentType)  : result.ToProblem();
    //}
    // use GetOfflineCourseVideoStream
    //[HttpGet("OfflineCourse-VideoStream/{CourseDetailId}/{studentId:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetOfflineCourseVideoStream(int CourseDetailId, int studentId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetOfflineCourseVideoStream(CourseDetailId, studentId, cancellationToken);
    //    if (result.IsSuccess)
    //    {
    //        // منع التحميل بإضافة Content-Disposition
    //        Response.Headers.Append("Content-Disposition", "inline; filename=\"video.mp4\"");
    //        return File(result.Value.FileStream, result.Value.ContentType);
    //    }

    //    return result.ToProblem();
    //    //return result.IsSuccess ? File(result.Value.FileStream, result.Value.ContentType) : result.ToProblem();
    //}
    // add GetCartoonVideoStream
    //[HttpGet("cartoon-video-stream/{CourseId:int}/{Lec:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    //public async Task<IActionResult> GetCartoonVideoStream(int CourseId, int Lec, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetCartoonVideoStream(CourseId, Lec, cancellationToken);
    //    if (result.IsSuccess)
    //    {
    //        // منع التحميل بإضافة Content-Disposition
    //        Response.Headers.Append("Content-Disposition", "inline; filename=\"video.mp4\"");
    //        return File(result.Value.FileStream, result.Value.ContentType);
    //    }

    //    return result.ToProblem();
    //    // return result.IsSuccess ? File(result.Value.FileStream, result.Value.ContentType) : result.ToProblem();
    //}
    // add GetCoursesByStudyLevelAsync

    //[HttpGet("Courses-StudyLevel/{studyLevelId}")]
    //[Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    //public async Task<IActionResult> GetCoursesByStudyLevel(int studyLevelId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetCoursesByStudyLevelAsync(studyLevelId, cancellationToken);
    //    return Ok(result);
    //}
    // add GetCoursesByPlanId
    [HttpGet("AnyCourses-name/{planId}/{studyLevelId}/{semesterId}")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Teacher}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetCoursesByPlanId(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetAnyCoursesNameAsync(planId, studyLevelId, semesterId, cancellationToken);
        return Ok(result);
    }
    //// add AddCourseCartonVideoAsync
    //[HttpPost("add-cartoon-video")]
    //[Authorize(Roles = $"{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> AddCourseCartonVideoAsync(AddCartoVideo request, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.AddCourseCartonVideoAsync(request, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}


    //[HttpDelete("delete-cartoon-video/{CourseId:int}/{Lec:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    //public async Task<IActionResult> DeleteCourseCartonVideoAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.DeleteCourseCartonVideoAsync(CourseId, Lec, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    //[HttpPut("update-cartoon-video")]
    //[Authorize(Roles = $"{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> UpdateCourseCartonVideoAsync( AddCartoVideo request, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.UpdateCourseCartonVideoAsync(request, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}

    //[HttpGet("OnlinOrOffline-courses-name-to-enroll/{studentId:int}/{planId:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetCoursesNameToEnrollAsync(int studentId, int planId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetCoursesNameToEnrollAsync(studentId , planId , cancellationToken);
    //    return Ok(result);
    //}
    // use GetCoursesByStudentIdAsync
    //[HttpGet("courses-by-student/{studentId:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetCoursesByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.StudentCoursesNowAsync(studentId, cancellationToken);
    //    return Ok(result);
    //}
    // use GetCoursesByTeacherIdAsync
    //[HttpGet("OfflineCourses-teachersName/{courseid:int}")]
    //[Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetCoursesByTeacherIdAsync(int courseid, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetCoursesByTeacherIdAsync(courseid, cancellationToken);
    //    return Ok(result);
    //}
    // use GetCourseOfflineLecturesAsync
    //[HttpGet("OfflineCourse-Lec/{courseId:int}/{teacherId:int}")]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetCourseOfflineLecturesAsync(int courseId, int teacherId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetCourseOfflineLecturesAsync(courseId, teacherId, cancellationToken);
    //    return Ok(result);
    //}
    // use GetAllLecturesAndCartoonVideosByCourseIdAsync
    //[HttpGet("course-lectures-and-cartoon-videos/{courseId:int}")]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //public async Task<IActionResult> GetAllLecturesAndCartoonVideosByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.GetAllLecturesAndCartoonVideosByCourseIdAsync(courseId, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}

    // use GetFirstLectureCourseDetailIdAsync

    [HttpGet("First-Lecture-CourseDetail/{Isprim}")]
    [AllowAnonymous]
    public async Task<IActionResult> FirstLectureCourseDetailId(bool Isprim, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetFirstLectureCourseDetailIdAsync(Isprim , cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }



}

