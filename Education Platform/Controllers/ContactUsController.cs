using Education_Platform.Entity.ContactUs;
using Education_Platform.Services;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Education_Platform.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class ContactUsController( IContactUsServices contactUsServices) : ControllerBase
{
    private readonly IContactUsServices contactUsServices = contactUsServices;

    [HttpPost("Add-problem")]
    public async Task<IActionResult> AddProblem([FromBody] UserProblem request, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID

        var result = await contactUsServices.AddProblemAsync(request, userId!, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpGet("Get-user-problems")]
    public async Task<IActionResult> GetUserProblems(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID

        var result = await contactUsServices.GetUserProblemsAsync(userId!, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-problem/{Problemid:int}")]
    public async Task<IActionResult> DeleteProblem(int Problemid, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Extracts ID
        var result = await contactUsServices.DeleteProblemAsync(Problemid, userId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
