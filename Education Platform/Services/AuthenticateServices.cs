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
    UserManager<User> userManagerr,
    Itoken itoken ,
    SignInManager<User> signInManagerr ,
    IHttpContextAccessor httpContextAccessor,
     IEmailService emailService,
     IOptions<JwtOptions> options,
    ILogger<ParentServices> logger) : IAuthenticateServices
{
    private readonly ApplicationDbContext dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManagerr;
    private readonly Itoken Token = itoken;
    private readonly SignInManager<User> _signInManager = signInManagerr;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IEmailService emailService = emailService;
    private readonly ILogger<ParentServices> logger = logger;
    private readonly JwtOptions _options = options.Value;

    private readonly int RefreshTokenDays = 1;

    public async Task<Result<UserRespones>> LoginAsync(userLogin userLogin, CancellationToken cancellationToken = default)
    {


        var usersinin = await _userManager.Users.FirstOrDefaultAsync(i => i.Email == userLogin.Email);
      
        if (usersinin is null)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);

        if (!usersinin.EmailConfirmed)
            return Result.Failure<UserRespones>(UserErrors.EmailNotConfirmed);


        var signInResult = await _signInManager
            .CheckPasswordSignInAsync(usersinin, userLogin.Password , true);

        if (!signInResult.Succeeded)
        {
            // var count = await _userManager.GetAccessFailedCountAsync(usersinin);

            //logger.LogInformation(
            //    "Failed login for {Email}. Count = {Count}",
            //    usersinin.Email,
            //    count);
  

            // 🔴 لو الحساب معمول له Lock
            if (signInResult.IsLockedOut)
                return Result.Failure<UserRespones>(UserErrors.LookUser);
           
            // 🔴 لو الباسورد غلط
            else
                return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);
        }

        var user = await dbContext.Users
            .Include(i => i.RefreshTokens)
            .Include(i => i.Parent)
            .Include(i => i.Teacher)
            .Include(i => i.Student)
            .Include(i => i.Admin)
            // .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Email == userLogin.Email, cancellationToken);

        if (user is null)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);

        var result = new UserRespones();
        result.Email = user.Email;
        result.Name = user.FirstName;
        result.userid = user.Id;
        if (user.Photo != null)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            result.Photo = $"{request!.Scheme}://{request.Host}/images/{user.Photo}";
        }


        var userRoles = (await _userManager.GetRolesAsync(user)).ToList();

        // if deleted teacher
        if (userRoles.Any(i => i == DefaultRoles.Teacher) && user.Teacher!.IsDeleted)
            return Result.Failure<UserRespones>(UserErrors.UserNotFoundError);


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
        result.Email = user.Email!;
        result.Name = user.FirstName;
        result.userid = user.Id;
        if (user.Photo != null)
        {
            var requests = _httpContextAccessor.HttpContext?.Request;
            result.Photo = $"{requests!.Scheme}://{requests.Host}/images/{user.Photo}";
        }

        var userRoles = (await _userManager.GetRolesAsync(user)).ToList();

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


    // For Get Password send code to Email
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

            // Hash the confirmation code
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var hashedCodeBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(code.ToString()));
            var hashedCode = Convert.ToBase64String(hashedCodeBytes);

            // Store hashed code and expiration time
            user.ConfirmCode = hashedCode;
            user.ConfirmCodeExpiresAt = DateTime.UtcNow.AddMinutes(30); // 30 minutes expiry
            user.TryCounter = 0; // reset try counter on new code generation

            // string body = $"Your password reset code is: {code}\n\nPlease use this code to reset your password. This code is valid for 30 minutes.";

            string body =
            $@"Your password reset code is: {code}

            Please use this code to reset your password.
            This code is valid for 30 minutes.

            ⚠️ Important:
            You have a maximum of 5 attempts to enter this code.
            If all attempts fail, you will need to request a new reset code.";



            //user.ConfirmCode = code.ToString();
            //user.TryCounter = 0; // reset try counter on new code generation
            //string body = $"Your password reset code is: {code}\n\nPlease use this code to reset your password. This code is valid for a limited time.";

            //use background job to send email
            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(Email, "Reset Password", body));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        return Result.Success();
    }


    // Get Code For Reset Password
    public async Task<Result> GetCodeForResetPassword(
    string email,
    string code,
    CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user == null)
            return Result.Failure(new Error("UserNotFound", "User not found.", 404));

        // Check lock
        if (user.TryCounter >= 5)
        {
            return Result.Failure(
                new Error("TooManyAttempts", "You have exceeded the maximum number of attempts.", 400));
        }

        // Check if code has expired
        if (!user.ConfirmCodeExpiresAt.HasValue || user.ConfirmCodeExpiresAt.Value < DateTime.UtcNow)
        {
            return Result.Failure(
                new Error("CodeExpired", "The verification code has expired. Please request a new one.", 400));
        }


        // Hash the input code for comparison
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashedInputCodeBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(code));
        var hashedInputCode = Convert.ToBase64String(hashedInputCodeBytes);

        // Compare hashed codes
        if (user.ConfirmCode == hashedInputCode)
        {
           // user.TryCounter = 0; // reset attempts
           // user.ConfirmCode = null; // Clear the code after successful verification
          //  user.ConfirmCodeExpiresAt = null; // Clear the expiry
          //  await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        // Wrong code
        user.TryCounter++;

        await dbContext.SaveChangesAsync(cancellationToken);

        if (user.TryCounter >= 5)
        {
            return Result.Failure(
                new Error("TooManyAttempts", "You have exceeded the maximum number of attempts.", 400));
        }

        return Result.Failure(
            new Error("InvalidCode", "The provided code is not valid.", 400));
    }

    // Reset Password

    public async Task<Result> ResetPassword(ResetPassword resetPasswordRequest, CancellationToken cancellationToken)
    {

        var user = await dbContext.Users.SingleOrDefaultAsync
            (i => i.Email == resetPasswordRequest.Email , cancellationToken);

        if (user == null)
        {
            return Result.Failure(UserErrors.UserNotFoundError);
        }

        var codeResult = await GetCodeForResetPassword(user.Email, resetPasswordRequest.ConfirmCode, cancellationToken);
        if (codeResult.IsFailure)
        {
            return codeResult;
        }
        // إنشاء رمز إعادة تعيين كلمة المرور
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        // إعادة تعيين كلمة المرور باستخدام Token
        var result = await _userManager.ResetPasswordAsync(user, token, resetPasswordRequest.NewPassword);

        if (!result.Succeeded)
        {
            // في حالة فشل عملية إعادة التعيين
           // var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(UserErrors.NotSavedError);
        }

        // تحديث الحقول الأخرى
        user.TryCounter = 0; // reset attempts
        user.ConfirmCode = null; // Clear the code after successful verification
        user.ConfirmCodeExpiresAt = null; // Clear the expiry
        user.Password = resetPasswordRequest.NewPassword; // Assuming you want to set the new password directly
        user.LockoutEnd = null;
        user.LockoutEnabled = false;
        user.AccessFailedCount = 0;

        await _userManager.UpdateAsync(user);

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
        var userRoles = (await _userManager.GetRolesAsync(user)).ToList();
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
