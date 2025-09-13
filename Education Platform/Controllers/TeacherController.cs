using Education_Platform.Entity.Teacher;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TeacherController(ITeacherServices teacherServices) : ControllerBase
{
    private readonly ITeacherServices teacherServices = teacherServices;
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost("Create-teacher")]
    public async Task<IActionResult> CreateTeacher([FromForm] CreateTeacher teacher)
    {
        var result = await teacherServices.CreateTeacherAsync(teacher);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("Update-teacher")]
    [Authorize(Roles = DefaultRoles.Teacher, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateTeacher([FromForm] UpdateTeacher teacher, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.UpdateTeacherAsync(teacher, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-teacher/{id:int}")]
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> DeleteTeacher(int id, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.DeleteTeacherAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [ProducesResponseType(typeof(TeacherProfile), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("teacher-profile/{teacherId:int}")]
    public async Task<IActionResult> GetTeacherProfileAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.GetTeacherProfileAsync(teacherId, cancellationToken);    
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    
    //[Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //[HttpGet("Courses-for-Teacher-in-Class/{teacherId:int}/{schoolClassId:int}")]
    //public async Task<IActionResult> CoursesForTeacherInSchoolClassAsync(int teacherId, int schoolClassId, CancellationToken cancellationToken = default)
    //{
    //    var result = await teacherServices.GetCoursesForTeacherInSchoolClassAsync(teacherId, schoolClassId,cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    // use TeacherAllRecordedCourses
    [ProducesResponseType(typeof(List<TeacherCoursesInStudyLevel>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("teacher-all-recorded-courses/{teacherId:int}")]
    public async Task<IActionResult> TeacherAllRecordedCoursesAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.TeacherAllRecordedCourses(teacherId, cancellationToken);
        return Ok(result);
    }
    [ProducesResponseType(typeof(ScheduleDayesTeacherDto), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("teacher-schedule/{teacherId:int}")]
    public async Task<IActionResult> GetTeacherScheduleAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.GetTeacherScheduleAsync(teacherId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use StartLectureAsync

    [Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost("start-lecture/{lecId:int}")]
    public async Task<IActionResult> StartLectureAsync(int lecId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.StartLectureAsync(lecId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EndLectureAsync
    [Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost("end-lecture/{lecId:int}")]
    public async Task<IActionResult> EndLectureAsync(int lecId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.EndLectureAsync(lecId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetTeacherClassesAndStudentsAsync
    [ProducesResponseType(typeof(List<TeacherClassesDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{DefaultRoles.Teacher},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("teacher-classes-and-students/{teacherId:int}")]
    public async Task<IActionResult> GetTeacherClassesAndStudentsAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.GetTeacherClassesAndStudentsAsync(teacherId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


}
