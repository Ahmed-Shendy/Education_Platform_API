using Education_Platform.Abstractions;
using Education_Platform.Entity.ContactUs;
using Education_Platform.Entity.Student;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]

public class StudentController(IstudentServices istudentServices ) : ControllerBase
{
    private readonly IstudentServices istudentServices = istudentServices;

    [HttpPut("Update-student")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateStudent([FromForm] UpdateStudent student)
    {
        var result = await istudentServices.UpdateStudentAsync(student, cancellationToken: default);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
   
    // add StudentInfoAsync
    [HttpGet("student-info/{id:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> StudentInfo(int studnetId, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.StudentInfoAsync(studnetId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    // GetStudentProfileAsync
    [HttpGet("student-profile/{id:int}")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentProfile(int id, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.GetStudentProfileAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


}
