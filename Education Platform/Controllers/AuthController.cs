using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Services.IServices;
using Education_Platform.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]

public class AuthController(IAuthenticateServices _authenticateServices) : ControllerBase
{
    private readonly IAuthenticateServices authenticateServices = _authenticateServices;

    [HttpPost("Login")]
    public async Task<IActionResult> LoginAsync(userLogin request, CancellationToken cancellationToken = default)
    {

        var result = await authenticateServices.LoginAsync(request, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();


    }
    // use LogoutAsync
    [HttpPost("Logout")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> LogoutAsync(UserLogout request, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.LogoutAsync(request, cancellationToken);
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
