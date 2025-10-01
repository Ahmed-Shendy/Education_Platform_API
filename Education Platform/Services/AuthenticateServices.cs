using Education_Platform.Authentication;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace Education_Platform.Services;

public class AuthenticateServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    Itoken itoken ,
    SignInManager<User> signInManager ,
    IHttpContextAccessor httpContextAccessor,
     IEmailService emailService,
     IOptions<JwtOptions> options,
    ILogger<ParentServices> logger) : IAuthenticateServices
{
    private readonly ApplicationDbContext dbContext = applicationDbContext;
    private readonly UserManager<User> userManager = userManager;
    private readonly Itoken Token = itoken;
    private readonly SignInManager<User> signInManager = signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IEmailService emailService = emailService;
    private readonly ILogger<ParentServices> logger = logger;
    private readonly JwtOptions _options = options.Value;

    private readonly int RefreshTokenDays = 1;

    public async Task<Result<UserRespones>> LoginAsync(userLogin userLogin, CancellationToken cancellationToken = default)
    {
       

        var user = await dbContext.Users
             .Include(i => i.RefreshTokens)
             .Include(i => i.Parent).Include(i => i.Teacher).Include(i => i.Student).Include(i => i.Admin)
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
            result.Photo = $"{request!.Scheme}://{request.Host}/images/{user.Photo}";
        }


        var userRoles = (await userManager.GetRolesAsync(user)).ToList();

        // if user teacher and isdeleted = true return id = -1
        if (userRoles.Any(i => i == DefaultRoles.Teacher))
        {
            if (user.Teacher!.IsDeleted == true)
            {
                return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);
            }
        }

        // get user id from table parent or teacher or student or admin
       // SetUserId(user, result, userRoles);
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

            // check if student is active at anther divce

            if (user.Student!.IsActive == true && user.Student.ExpiredAt > DateTime.UtcNow)
            {
                return Result.Failure<UserRespones>(UserErrors.ActiveAnotherDivce);
            }
            else
            {
                result.Id = user.Student!.Id;
                user.Student.IsActive = true;
                user.Student.ExpiredAt = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes); // set ExpiredAt to 30 minutes from now
            }
            // delete old refresh token
            var oldRefreshTokens = user.RefreshTokens.ToList();
            if (oldRefreshTokens.Any())
            {
                dbContext.RemoveRange(oldRefreshTokens);
            }
        }
        else
        {
            result.Id = user.Admin!.Id;
        }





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

        //// الخطوة 1: تحديث الرمز المميز القديم مباشرة
        //var updatedRows = await dbContext.refreshTokens
        //    .Where(rt => rt.Token == request.RefrehToken && rt.IsActive)
        //    .ExecuteUpdateAsync(updates => updates.SetProperty(rt => rt.RevokedOn, DateTime.UtcNow));

        //// إذا لم يتم تحديث أي صف، فهذا يعني أن الرمز المميز غير صحيح أو غير نشط
        //if (updatedRows == 0) return Result.Failure<UserRespones>(UserErrors.InvalidToken);



        var user = await dbContext.Users
            .Include(i => i.RefreshTokens)
            .Include(i => i.Parent).Include(i => i.Teacher).Include(i => i.Student).Include(i => i.Admin)
            .FirstOrDefaultAsync(i => i.Email == UserEmail, cancellationToken);

        if (user is null)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);


        var userRefreshToken = user.RefreshTokens.
            FirstOrDefault(x => x.Token == request.RefrehToken && x.IsActive);

        if (userRefreshToken is null)
            return Result.Failure<UserRespones>(UserErrors.InvalidToken);

        // ***to stop Refresh token and remove it from database***
        userRefreshToken.RevokedOn = DateTime.UtcNow;
        //user.RefreshTokens.Remove(userRefreshToken);

        


        var result = new UserRespones();
        result.Email = user.Email;
        result.Name = user.FirstName;
        result.userid = user.Id;
        if (user.Photo != null)
        {
            var requests = _httpContextAccessor.HttpContext?.Request;
            result.Photo = $"{requests!.Scheme}://{requests.Host}/images/{user.Photo}";
        }

        var userRoles = (await userManager.GetRolesAsync(user)).ToList();

        // SetUserId(user, result, userRoles);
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
            if (user.Student!.IsActive == false)
                return Result.Failure<UserRespones>(UserErrors.userShoudActiveToUseThisEndpoint);

            result.Id = user.Student!.Id;
            user.Student.ExpiredAt = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes); // set ExpiredAt to 30 minutes from now
            // delete old refresh token
            //user.RefreshTokens.Remove(userRefreshToken);
            //userRefreshToken.RevokedOn = DateTime.UtcNow; // ensure token is revoked
        }
        else
        {
            result.Id = user.Admin!.Id;
        }
        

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
       // await userManager.UpdateAsync(user);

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
           // user.Student.IsActive = true;
            user.Student.ExpiredAt = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes); // set ExpiredAt to 30 minutes from now
          
        }
        else
        {
            result.Id = user.Admin!.Id;
        }
    }


    // / For Get Password
    public async Task<Result> ForGetPassword(string Email, CancellationToken cancellationToken)
    {
        var emailAttribute = new System.ComponentModel.DataAnnotations.EmailAddressAttribute();
        if (!emailAttribute.IsValid(Email))
        {
            return Result.Failure(new Error("InvalidEmail", "The provided email address is not valid.", 400));
        }

        var user = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == Email && i.EmailConfirmed, cancellationToken);
        if (user != null)
        {
            Random random = new Random();
            var code = random.Next(100000, 999999);
            user.ConfirmCode = code.ToString();
            string body = $"Your password reset code is: {code}\n\nPlease use this code to reset your password. This code is valid for a limited time.";

            //use background job to send email
            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(Email, "Reset Password", body));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        return Result.Success();
    }


    // Get Code For Reset Password
    public async Task<Result> GetCodeForResetPassword(string Email, string code, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == Email && i.ConfirmCode == code, cancellationToken);
        if (user != null) 
            return Result.Success();

        return Result.Failure(new Error("InvalidCode", "The provided code is not valid.", 400));
    }

    // Reset Password

    public async Task<Result> ResetPassword(ResetPassword resetPasswordRequest, CancellationToken cancellationToken)
    {

        var user = await dbContext.Users.SingleOrDefaultAsync
            (i => i.Email == resetPasswordRequest.Email && i.ConfirmCode == resetPasswordRequest.ConfirmCode, cancellationToken);

        if (user == null)
            return Result.Failure(UserErrors.UserNotFoundError);

        // إنشاء رمز إعادة تعيين كلمة المرور
        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        // إعادة تعيين كلمة المرور باستخدام Token
        var result = await userManager.ResetPasswordAsync(user, token, resetPasswordRequest.NewPassword);

        if (!result.Succeeded)
        {
            // في حالة فشل عملية إعادة التعيين
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(UserErrors.NotSavedError);
        }

        // تحديث الحقول الأخرى
        user.ConfirmCode = null;
        user.Password = resetPasswordRequest.NewPassword; // Assuming you want to set the new password directly
        user.LockoutEnd = null;
        user.LockoutEnabled = false;
        user.AccessFailedCount = 0;

        await userManager.UpdateAsync(user);

        return Result.Success();
    }

    public async Task<Result> LogoutAsync(UserLogout request , CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
             .Include(i => i.RefreshTokens)
             .Include(i => i.Student)
            .SingleOrDefaultAsync(i => i.Id == request.UserId, cancellationToken);
        if (user is null)
            return Result.Failure(UserErrors.UserNotFoundError);
        var userRoles = (await userManager.GetRolesAsync(user)).ToList();
        // if user student set isactive = false and ExpiredAt = null
        if (userRoles.Any(i => i == DefaultRoles.Student))
        {
            if (user.Student != null)
            {
                user.Student.IsActive = false;
                user.Student.ExpiredAt = null;
            }
            // user.RefreshTokens.Clear();
            //// delete all refresh token
            //var oldRefreshTokens = user.RefreshTokens.ToList();
            //if (oldRefreshTokens.Any())
            //{
            //    dbContext.RemoveRange(oldRefreshTokens);
            //}

            // حفظ تغييرات الطالب أولاً
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var userRefreshToken = user.RefreshTokens.
             FirstOrDefault(x => x.Token == request.RefToken );
      
        if (userRefreshToken == null)
            return Result.Failure(UserErrors.InvalidToken);

        // ***to stop Refresh token and remove it from database***
         userRefreshToken.RevokedOn = DateTime.UtcNow;
        //user.RefreshTokens.Remove(userRefreshToken);
        // حفظ التغييرات الخاصة بـ token
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }



    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(count: 64));
    }


}
