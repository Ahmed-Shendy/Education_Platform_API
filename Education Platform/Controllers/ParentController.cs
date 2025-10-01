using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;
using Education_Platform.Services;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]

public class ParentController ( IParentServices parentServices , IstudentServices istudentServices) : ControllerBase
{
    private readonly IParentServices parentServices = parentServices;
    private readonly IstudentServices istudentServices = istudentServices;

    [HttpPost("create-parent")]
    public async Task<IActionResult> CreateParentAsync([FromBody] CreateParent request, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.CreateParentAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpPut("update-parent")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> UpdateParentAsync([FromBody] UpdateParent request, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.UpdateParentAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpDelete("delete-parent/{id}")]
    [Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> DeleteParentAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.DeleteParentAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    // add GetParentInfoAsync
    [HttpGet("Parent-info")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetParentInfoAsync(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID

        var result = await parentServices.GetParentInfoAsync(userId! , cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }



    [HttpPost("Create-student")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> CreateStudent([FromForm] CreateStudent student , CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.CreateStudentAsync(student , cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("Create-student-for-disabled")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> CreateStudentForDisabled([FromForm] CreateStudentForDisabled student , CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.CreateStudentForDisabledAsync(student , cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpDelete("Delete-student-application/{studentId:int}/{parentId:int}")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Parent}" , AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> DeleteStudent(int studentId, int parentId, CancellationToken cancellationToken = default)
    {

        // var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID 
        var result = await istudentServices.DeleteStudentAsync(studentId, parentId!, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


    // add GetStudentApplicationFormAsync
    [HttpGet("student-applications/{parentId}")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentApplicationFormAsync(int parentId  , CancellationToken cancellationToken = default)
    {
       
        var result = await istudentServices.GetStudentApplicationAsync(parentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("student-application-info/{studentId}/{parentId}")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentApplicationFormByIdAsync(int studentId, int parentId, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.GetStudentApplicationFormByIdAsync(studentId, parentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // add update_student_application
    [HttpPut("Update-student-application")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateStudentApplication([FromForm] updateStudentApplicationForm request, CancellationToken cancellationToken = default)
    {
        var result = await istudentServices.UpdateStudentApplicationAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // ParentProfileAsync enpint
    [ProducesResponseType(typeof(ParentProfile), StatusCodes.Status200OK)]
    [HttpGet("profile/{parentId}")]
    [Authorize(Roles = $"{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> ParentProfileAsync(int parentId, CancellationToken cancellationToken = default)
    {
       // var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID

        var result = await parentServices.ParentProfileAsync(parentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use UploadParentProofEmploymentAsync
    [HttpPost("upload-proof-employment")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UploadParentProofEmploymentAsync([FromForm] uploadParentFile request, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.UploadParentProofEmploymentAsync(request, cancellationToken);
        return result.IsSuccess ? Ok() : result.ToProblem();
    }
    // use GetParentChildrenAsync
    [HttpGet("children/{parentId}")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetParentChildrenAsync(int parentId, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.GetParentChildrenAsync(parentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use CreateStudentApplyAsync
    [HttpPost("create-student-apply")]
    [Authorize(Roles = DefaultRoles.Parent, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> CreateStudentApplyAsync( StudentApplyDTO request, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.CreateStudentApplyAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }



}
