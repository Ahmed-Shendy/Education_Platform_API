using Education_Platform.Authentication;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Education_Platform.Services;

public class AuthenticateServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    Itoken itoken ,
    SignInManager<User> signInManager ,
    IHttpContextAccessor httpContextAccessor,
    ILogger<ParentServices> logger) : IAuthenticateServices
{
    private readonly ApplicationDbContext dbContext = applicationDbContext;
    private readonly UserManager<User> userManager = userManager;
    private readonly Itoken Token = itoken;
    private readonly SignInManager<User> signInManager = signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly ILogger<ParentServices> logger = logger;

    private readonly int RefreshTokenDays = 14;

    public async Task<Result<UserRespones>> LoginAsync(userLogin userLogin, CancellationToken cancellationToken = default)
    {

        var user = await dbContext.Users.
             Include(i => i.Parent).Include(i => i.Teacher).Include(i => i.Student).Include(i => i.Admin)
            .SingleOrDefaultAsync(i => i.Email == userLogin.Email, cancellationToken);

        if (user is null)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);

        var isValidPassword = await signInManager.PasswordSignInAsync(user, userLogin.Password, false, true);


        if (user.LockoutEnd != null)
        {
            if (user.LockoutEnd > DateTime.UtcNow)
                return Result.Failure<UserRespones>(UserErrors.LookUser);
            // return new UserRespones { Name = "Looked user For 5 Minutes" };
        }
        if (!isValidPassword.Succeeded)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);

        if (user.EmailConfirmed == false)
            return Result.Failure<UserRespones>(UserErrors.EmailNotConfirmed);


        var result = new UserRespones();
        result.Email = user.Email;
        result.Name = user.FirstName;
        result.userid = user.Id;
        if (user.Photo != null)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            result.Photo = $"{request!.Scheme}://{request.Host}/GetStaticFiles/images/{user.Photo}";
        }


        var userRoles = (await userManager.GetRolesAsync(user)).ToList();

        SetUserId(user, result, userRoles);

        var (token, expiresIn) = Token.GenerateToken(result, userRoles);
        result.Token = token;
        result.Roles = userRoles;
        result.ExpiresIn = expiresIn;
        result.RefreshToken = GenerateRefreshToken();
        result.RefreshTokenExpiretion = DateTime.UtcNow.AddDays(RefreshTokenDays);
        user.RefreshTokens.Add(new RefreshToken
        {
            Token = result.RefreshToken,
            ExpiresOn = result.RefreshTokenExpiretion,
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(result);
    }

    public async Task<Result<UserRespones>> GetRefreshToken(UserRefreshToken request, CancellationToken cancellationToken = default)
    {

        var UserEmail = Token.ValisationToken(request.Token);

        if (UserEmail is null)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);


        var user = await dbContext.Users
            . Include(i => i.Parent).Include(i => i.Teacher).Include(i => i.Student).Include(i => i.Admin)
            .SingleOrDefaultAsync(i => i.Email == UserEmail, cancellationToken);

        if (user is null)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);


        var userRefreshToken = user.RefreshTokens.
            SingleOrDefault(x => x.Token == request.RefrehToken && x.IsActive);

        if (userRefreshToken is null)
            return Result.Failure<UserRespones>(UserErrors.InvalidToken);

        // ***to stop Refresh token
        userRefreshToken.RevokedOn = DateTime.UtcNow;

        var result = new UserRespones();
        result.Email = user.Email;
        result.Name = user.FirstName;
        result.userid = user.Id;
        if (user.Photo != null)
        {
            var requests = _httpContextAccessor.HttpContext?.Request;
            result.Photo = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{user.Photo}";
        }

        var userRoles = (await userManager.GetRolesAsync(user)).ToList();

        SetUserId(user, result, userRoles);

        var (newtoken, expiresIn) = Token.GenerateToken(result, userRoles);
        result.Token = newtoken;
        result.ExpiresIn = expiresIn;
        result.Roles = userRoles;
        result.RefreshToken = GenerateRefreshToken();
        result.RefreshTokenExpiretion = DateTime.UtcNow.AddDays(RefreshTokenDays);

        user.RefreshTokens.Add(new RefreshToken
        {
            Token = result.RefreshToken,
            ExpiresOn = result.RefreshTokenExpiretion
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        await userManager.UpdateAsync(user);

        return Result.Success(result);
    }
    private void SetUserId(User user, UserRespones result, List<string> userRoles)
    {
        if (userRoles.Any(i => i == DefaultRoles.Parent))
        {
            result.Id = user.Parent!.Id;
        }
        else if (userRoles.Any(i => i == DefaultRoles.Teacher))
        {
            result.Id = user.Teacher!.Id;
        }
        else if (userRoles.Any(i => i == DefaultRoles.Student))
        {
            result.Id = user.Student!.Id;
        }
        else
        {
            result.Id = user.Admin!.Id;
        }
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(count: 64));
    }


}
