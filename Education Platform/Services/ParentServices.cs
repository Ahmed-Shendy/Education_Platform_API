using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Services.IServices;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Education_Platform.Services;

public class ParentServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    IWebHostEnvironment webHostEnvironment,
       IEmailService emailService ,
    ILogger<ParentServices> logger) : IParentServices
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
    private readonly IEmailService emailService = emailService;
    private readonly ILogger<ParentServices> _logger = logger;
    private readonly string _imagesPath = $"{webHostEnvironment.WebRootPath}/images/parents";

    public async Task<Result<bool>> CreateParentAsync(CreateParent request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        // Check if email already exists
        var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (emailExists)
        {
            return Result.Failure<bool>(UserErrors.EmailUnque);
        }

        // Check if SSN already exists
        //var ssnExists = await _dbContext.Users.AnyAsync(u => u.SSN == request.SSN, cancellationToken);
        //if (ssnExists)
        //{
        //    return Result.Failure<CreateParent>(ParentErrors.SSNUniqueError);
        //}

        // Create User
        var user = request.Adapt<User>();
        user.UserName = request.Email;
        user.EmailConfirmed = true;

        var createUserResult = await _userManager.CreateAsync(user, request.Password);
        if (!createUserResult.Succeeded)
        {
            _logger.LogError("User creation failed: {Errors}", string.Join(", ", createUserResult.Errors.Select(e => e.Description)));
            return Result.Failure<bool>(UserErrors.NotSavedError);
        }

        // Add Roles to user
        await _userManager.AddToRoleAsync(user, DefaultRoles.Parent);

        // Create Parent
        var parent = request.Adapt<Parent>();
        parent.UserId = user.Id;


        // Add phones if any
        if (request.AllPhones != null && request.AllPhones.Any())
        {
            parent.Phones = request.AllPhones.Select(p => new ParentPhone
            {
                Phone = p,
                ParentId = parent.Id
            }).ToList();
        }

        // Add jobs if any
        if (request.Jobs != null && request.Jobs.Any())
        {
            parent.Jobs = request.Jobs.Select(j => new ParentJob
            {
                Job = j.Job,
                Gender = j.Gender,
                ParentId = parent.Id
            }).ToList();
        }

        // sending email to user

        var emailContent = $"Dear {user.FirstName},\r\n\r\nWe’re delighted to welcome you and your child to [Education Platform], our safe and engaging learning platform designed for preschool and primary school students.\r\n\r\nWhy Choose Us?\r\n✅ Personalized Learning: Fun, age-appropriate lessons for Kindergarten & Primary levels\r\n✅ Interactive Activities: Games, videos, and quizzes that make learning exciting\r\n✅ Parent Dashboard: Track your child’s progress in real-time\r\n✅ Safe & Secure: A child-friendly digital environment\r\n\r\nHow to Get Started:\r\n1️⃣ Log in to your parent account\r\n2️⃣ Explore our Preschool (KG) or Primary learning paths\r\n3️⃣ Let your child discover joyful learning!\r\n\r\n\r\n\r\nWe’re here to support your child’s educational journey every step of the way.\r\n\r\nBest regards, .";
        var Subject = "🌟 Welcome to [Platform Name] – Where Young Minds Shine!";
        BackgroundJob.Enqueue(() => emailService.SendEmailAsync(user.Email, Subject, emailContent));

        await _dbContext.Parents.AddAsync(parent, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true); 
    }
    // display parent info

    public async Task<Result<ParentInfo>> GetParentInfoAsync(string userId, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .Include(p => p.Phones)
            .Include(p => p.Jobs)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        var result = new ParentInfo
        {
            FirstName = parent.User.FirstName,
            SecondName = parent.User.SecondName,
            ThirdName = parent.User.ThirdName ?? null,
            Country = parent.User.Country,
            Governorate = parent.User.Governorate,
            Email = parent.User.Email,
            Password = parent.User.Password,
            Jobs = parent.Jobs.Select(i => new ParentJobDto
            {
                Job = i.Job,
                Gender = i.Gender
            }).ToList(),
            AllPhones = parent.Phones.Select(i => i.Phone).ToList()
        };

        return Result.Success(result);
    }






    public async Task<Result<bool>> UpdateParentAsync(UpdateParent request, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .Include(p => p.Phones)
            .Include(p => p.Jobs)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (parent == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        // Check if email is being changed and if new email already exists
        if (parent.User!.Email != request.Email)
        {
            var emailExists = await _dbContext.Users
                .AnyAsync(u => u.Email == request.Email && u.Id != parent.UserId, cancellationToken);
            if (emailExists)
            {
                return Result.Failure<bool>(UserErrors.EmailUnque);
            }
        }


        // Update password if provided
        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(parent.User);
            var result = await _userManager.ResetPasswordAsync(parent.User, token, request.Password);
            if (!result.Succeeded)
            {
                _logger.LogError("Password reset failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return Result.Failure<bool>(UserErrors.PasswordUpdateFailed);
            }
            parent.User.Password = request.Password;

        }

        // Update parent properties
        parent = request.Adapt(parent);
        //parent.User!.Email = request.Email;
        //parent.User.UserName = request.Email;

        //parent.User = request.Adapt(parent.User);
        parent.User.Email = request.Email;
        parent.User.UserName = request.Email;
        parent.User.FirstName = request.FirstName;
        parent.User.SecondName = request.SecondName;
        parent.User.ThirdName = request.ThirdName ?? null ;
        parent.User.Country = request.Country;
        parent.User.Governorate = request.Governorate;


        // Update phones
        if (request.AllPhones != null)
        {
            // Remove existing phones not in the request
            var phonesToRemove = parent.Phones!
                .Where(p => !request.AllPhones.Any(rp => rp == p.Phone))
                .ToList();

            foreach (var phone in phonesToRemove)
            {
                parent.Phones.Remove(phone);
            }

            // Add new phones
            foreach (var phone in request.AllPhones)
            {
                if (!parent.Phones.Any(p => p.Phone == phone))
                {
                    parent.Phones.Add(new ParentPhone
                    {
                        Phone = phone,
                        ParentId = parent.Id
                    });
                }
            }
        }

        // Update jobs
        if (request.Jobs != null)
        {
            // Remove existing jobs not in the request
            var jobsToRemove = parent.Jobs
                .Where(j => !request.Jobs.Any(rj => rj.Job == j.Job))
                .ToList();

            foreach (var job in jobsToRemove)
            {
                parent.Jobs.Remove(job);
            }

            // Add new jobs
            foreach (var job in request.Jobs)
            {
                var existingJob = parent.Jobs.FirstOrDefault(j => j.Job == job.Job);
                if (existingJob != null)
                {
                    existingJob.Gender = job.Gender;
                }
                else
                {
                    parent.Jobs.Add(new ParentJob
                    {
                        Job = job.Job,
                        Gender = job.Gender,
                        ParentId = parent.Id
                    });
                }
            }
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating parent");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }

    }

    public async Task<Result<bool>> DeleteParentAsync(int id, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (parent == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }
    
        try
        {
            // Delete parent first to avoid reference issues
            _dbContext.Parents.Remove(parent);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Then delete user
            if (parent.User != null)
            {
                var result = await _userManager.DeleteAsync(parent.User);
                if (!result.Succeeded)
                {
                    _logger.LogError("User deletion failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    return Result.Failure<bool>(UserErrors.UserDeleteError);
                }
            }

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting parent");
            return Result.Failure<bool>(UserErrors.UserDeleteError);
        }
    }

    // Add Parent profile 
    public async Task<Result<bool>> AddParentProfileAsync(int parentId, IFormFile photo, CancellationToken cancellationToken = default)
    {
        if (photo == null || photo.Length == 0)
        {
            return Result.Failure<bool>(UserErrors.PhotoUploadError);
        }
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == parentId, cancellationToken);
        if (parent == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }
        // Save photo to server
        var fileName = $"{Guid.NewGuid()}_{photo.FileName}";
        var filePath = Path.Combine(_imagesPath, fileName);
        try
        {
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading photo");
            return Result.Failure<bool>(UserErrors.PhotoUploadError);
        }
        // Update parent photo
        parent.User!.Photo = fileName;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating parent photo");
            return Result.Failure<bool>(UserErrors.PhotoUploadError);
        }
    }

}
