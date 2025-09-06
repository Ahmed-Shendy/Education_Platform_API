using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthenticateServices authenticateServices) : ControllerBase
{
    private readonly IAuthenticateServices authenticateServices = authenticateServices;

    [HttpPost("Login")]
    public async Task<IActionResult> LoginAsync(userLogin request, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.LoginAsync(request, cancellationToken);
     
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();


    }
    // use LogoutAsync
    [HttpPost("Logout/{userId}")]
    [Authorize( AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> LogoutAsync(string userId, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.LogoutAsync(userId, cancellationToken);
        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("Get-RefreshToken")]
    public async Task<IActionResult> RefreshToken(UserRefreshToken request, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.GetRefreshToken(request, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpPost("Forget-Password")]
    public async Task<IActionResult> ForgetPassword(string Email, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.ForGetPassword(Email, cancellationToken);
        return result.IsSuccess ? Ok() : result.ToProblem();
    }
    [HttpPost("Get-Code-For-Reset-Password")]
    public async Task<IActionResult> GetCodeForResetPassword(string Email, string code, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.GetCodeForResetPassword(Email, code, cancellationToken);
        return result.IsSuccess ? Ok() : result.ToProblem();
    }
    [HttpPost("Reset-Password")]
    public async Task<IActionResult> ResetPassword(ResetPassword resetPasswordRequest, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.ResetPassword(resetPasswordRequest, cancellationToken);
        return result.IsSuccess ? Ok() : result.ToProblem();
    }
}
