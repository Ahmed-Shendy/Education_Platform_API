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

    [HttpPost("Create-student")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> CreateStudent([FromForm] CreateStudent student)
    {
        var result = await istudentServices.CreateStudentAsync(student);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("Create-student-for-disabled")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> CreateStudentForDisabled([FromForm] CreateStudentForDisabled student)
    {
        var result = await istudentServices.CreateStudentForDisabledAsync(student);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("Update-student")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateStudent([FromForm] UpdateStudent student)
    {
        var result = await istudentServices.UpdateStudentAsync(student, cancellationToken: default);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-student/{studentId:int}/{parentId:int}")]
    [Authorize(Roles = DefaultRoles.Parent , AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> DeleteStudent(int studentId , int parentId, CancellationToken cancellationToken = default)
    {
      
       // var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID 
        var result = await istudentServices.DeleteStudentAsync(studentId , parentId!, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // add StudentInfoAsync
    [HttpGet("student-info/{id:int}")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> StudentInfo(int studnetId, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.StudentInfoAsync(studnetId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


}
