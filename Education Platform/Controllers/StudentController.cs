using Education_Platform.Entity.ContactUs;
using Education_Platform.Entity.Student;
using Education_Platform.Errors;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = DefaultRoles.Student, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class StudentController(IstudentServices istudentServices ) : ControllerBase
{
    private readonly IstudentServices istudentServices = istudentServices;

    [AllowAnonymous]
    [HttpPost("Create-student")]
    public async Task<IActionResult> CreateStudent([FromForm] CreateStudent student)
    {
        var result = await istudentServices.CreateStudentAsync(student);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("Create-student-for-disabled")]
    public async Task<IActionResult> CreateStudentForDisabled([FromForm] CreateStudentForDisabled student)
    {
        var result = await istudentServices.CreateStudentForDisabledAsync(student);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("Update-student")]
    public async Task<IActionResult> UpdateStudent([FromForm] UpdateStudent student)
    {
        var result = await istudentServices.UpdateStudentAsync(student, cancellationToken: default);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-student/{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.DeleteStudentAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

   

}
