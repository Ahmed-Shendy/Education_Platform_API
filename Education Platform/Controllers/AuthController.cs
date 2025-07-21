using Education_Platform.Entity.User;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthenticateServices authenticateServices) : ControllerBase
{
    private readonly IAuthenticateServices authenticateServices = authenticateServices;

    [HttpPost("Login")]
    //[ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginAsync(userLogin request, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.LoginAsync(request, cancellationToken);
     
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();


    }
    [HttpPost("Get-RefreshToken")]
    public async Task<IActionResult> RefreshToken(UserRefreshToken request, CancellationToken cancellationToken = default)
    {
        var result = await authenticateServices.GetRefreshToken(request, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();


    }

}
