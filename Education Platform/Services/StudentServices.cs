using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading;

namespace Education_Platform.Services;

public class StudentServices  (
    ApplicationDbContext applicationDbContext, 
    UserManager<User> userManager,
    IWebHostEnvironment webHostEnvironment,
    IEmailService emailService ,
      IHttpContextAccessor httpContextAccessor,
     ILogger<StudentServices> logger) : IstudentServices
{
    private readonly ApplicationDbContext dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
    private readonly IEmailService emailService = emailService;
    private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;
    private readonly ILogger<StudentServices> logger = logger;
    private readonly string _imagesPath = $"{webHostEnvironment.WebRootPath}/images";
    private readonly string _filesPath = $"{webHostEnvironment.WebRootPath}/files";


    public async Task<Result<bool>> CreateStudentAsync(CreateStudent request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNullReferenceError);
        }

        // check parent if exist
        // Add after the student check and before the email validation:

        var parentExists = await dbContext.Parents
            .Include(i => i.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.ParentId, cancellationToken);

        if (parentExists == null)
        {
            return Result.Failure<bool>(ParentErrors.ParentNotFoundError);
        }

        // Check if stage exists
        var stageExists = await dbContext.Stages
            .AnyAsync(s => s.Id == request.StageId, cancellationToken);

        if (!stageExists)
        {
            return Result.Failure<bool>(StudentErrors.InvalidStage);
        }

        // Check if study level exists and belongs to the specified stage
        var studyLevelExists = await dbContext.StudyLevels
            .AnyAsync(sl => sl.Id == request.StudyLevelId && sl.StageId == request.StageId, cancellationToken);

        if (!studyLevelExists)
        {
            return Result.Failure<bool>(StudentErrors.InvalidStudyLevel);
        }





        var EmailIsvalid = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == request.Email);
        if (EmailIsvalid != null)
            return Result.Failure<bool>(StudentErrors.EmailUnque);
        

        var user = request.Adapt<User>();
        user.UserName = request.Email; 
        user.EmailConfirmed = false;
        user.SecondName = parentExists.User.FirstName;
        user.ThirdName = parentExists.User.SecondName ?? null;
        var save = await _userManager.CreateAsync(user, user.Password);
        if (save.Succeeded)
        {
            // Add Roles to user
            await _userManager.AddToRoleAsync(user, DefaultRoles.Student);

            var student = request.Adapt<Student>();
            student.UserId = user.Id;
            student.IsDisabled = false; // Set IsDisabled to false for regular students
            student.StageId = request.StageId; // Set the StageId from the request
            student.StudyLevelId = request.StudyLevelId; // Set the StudyLevelId from the request
            student.ParentId = request.ParentId; // Set the ParentId from the request
            student.SemesterId = request.semesterId; // Set the SemesterId from the request
          //  student.Religion = request.Religion; // Set the Religion from the request

            //save photo
            if (request.PhotoPath != null && request.PhotoPath.Length > 0)
            {
                try
                {
                    
                    // اسم الملف بدون الامتداد + استبدال المسافات
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.PhotoPath.FileName).Replace(" ", "_");
                    // الامتداد
                    string extension = Path.GetExtension(request.PhotoPath.FileName).ToLower();
                    // التاريخ + الساعة والدقيقة
                    string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                    // تركيب الاسم الجديد
                    string FileName = $"{fileNameWithoutExt}_{today}{extension}";

                    var path = Path.Combine(_imagesPath, FileName);
                    if (request.PhotoPath != null)
                    {
                        using var stream = File.Create(path);
                        await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                       user.Photo = FileName;
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error uploading user photo");
                    // Clean up user if photo upload fails
                    await _userManager.DeleteAsync(user);
                    return Result.Failure<bool>(UserErrors.PhotoUploadError);
                }
               
            }
            //save last_educational_qualifications
            if (request.Last_educational_qualifications != null && request.Last_educational_qualifications.Length > 0)
            {
                
                // اسم الملف بدون الامتداد + استبدال المسافات
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.Last_educational_qualifications.FileName).Replace(" ", "_");
                // الامتداد
                string extension = Path.GetExtension(request.Last_educational_qualifications.FileName).ToLower();
                // التاريخ + الساعة والدقيقة
                string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                // تركيب الاسم الجديد
                string FileName = $"{fileNameWithoutExt}_{today}{extension}";

                var path = Path.Combine(_filesPath, FileName);
                using var stream = File.Create(path);
                await request.Last_educational_qualifications.CopyToAsync(stream, cancellationToken);
                student.Last_educational_qualification = FileName;
            }
            // save student stage



            // sending email to user

            //var emailContent = $"Welcome {user.FirstName}, Hi there, Super Learner! 🌟\r\n\r\nWe’re so excited to have you join our fun and interactive learning platform! Get ready to explore amazing lessons, games, and quizzes that make studying exciting. �📚➕➗\r\n\r\nHere’s what’s waiting for you:\r\n\r\nInteractive lessons 🎥\r\n\r\nFun educational games 🎮\r\n\r\nExciting quizzes ✨\r\n\r\n👉 Start your learning adventure now.";
            //var Subject = "🎉 Welcome to Our Learning Platform!";
            //BackgroundJob.Enqueue(() => emailService.SendEmailAsync(user.Email, Subject, emailContent));

            await dbContext.Students.AddAsync(student, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        var error = save.Errors.ToList();
        logger.LogError("User creation failed: {error}", error[0].Description);
        return Result.Failure<bool>(StudentErrors.StudentNotSavedError);
    }


    public async Task<Result<bool>> CreateStudentForDisabledAsync(CreateStudentForDisabled request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNullReferenceError);
        }

        // check parent if exist
        // Add after the student check and before the email validation:
      
        var parentExists = await dbContext.Parents
             .Include(i => i.User)
             .AsNoTracking()
             .FirstOrDefaultAsync(p => p.Id == request.ParentId, cancellationToken);

        if (parentExists == null)
        {
            return Result.Failure<bool>(ParentErrors.ParentNotFoundError);
        }

        // Check if stage exists
        var stageExists = await dbContext.Stages
            .AnyAsync(s => s.Id == request.StageId, cancellationToken);

        if (!stageExists)
        {
            return Result.Failure<bool>(StudentErrors.InvalidStage);
        }

        // Check if study level exists and belongs to the specified stage
        var studyLevelExists = await dbContext.StudyLevels
            .AnyAsync(sl => sl.Id == request.StudyLevelId && sl.StageId == request.StageId, cancellationToken);

        if (!studyLevelExists)
        {
            return Result.Failure<bool>(StudentErrors.InvalidStudyLevel);
        }






        var EmailIsvalid = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == request.Email);
        if (EmailIsvalid != null)
            return Result.Failure<bool>(StudentErrors.EmailUnque);
        

        var user = request.Adapt<User>();
        user.UserName = request.Email; 
        user.EmailConfirmed = false;
        user.SecondName = parentExists.User.FirstName;
        user.ThirdName = parentExists.User.SecondName ?? null;
        var save = await _userManager.CreateAsync(user, user.Password);
        if (save.Succeeded)
        {
            // Add Roles to user
            await _userManager.AddToRoleAsync(user, DefaultRoles.Student);

            var student = request.Adapt<Student>();
            student.UserId = user.Id;
            student.IsDisabled = true;
            student.StageId = request.StageId; // Set the StageId from the request
            student.StudyLevelId = request.StudyLevelId; // Set the StudyLevelId from the request
            student.ParentId = request.ParentId; // Set the ParentId from the request
            student.SemesterId = request.semesterId; // Set the SemesterId from the request

            //save photo
            if (request.PhotoPath != null && request.PhotoPath.Length > 0)
            {
                try
                {
                    
                    // اسم الملف بدون الامتداد + استبدال المسافات
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.PhotoPath.FileName).Replace(" ", "_");
                    // الامتداد
                    string extension = Path.GetExtension(request.PhotoPath.FileName).ToLower();
                    // التاريخ + الساعة والدقيقة
                    string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                    // تركيب الاسم الجديد
                    string FileName = $"{fileNameWithoutExt}_{today}{extension}";

                    var path = Path.Combine(_imagesPath, FileName);
                    if (request.PhotoPath != null)
                    {
                        using var stream = File.Create(path);
                        await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                        user.Photo = FileName;
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error uploading user photo");
                    // Clean up user if photo upload fails
                    await _userManager.DeleteAsync(user);
                    return Result.Failure<bool>(UserErrors.PhotoUploadError);
                }
            }
            //save last_educational_qualifications
            if (request.Last_educational_qualifications != null && request.Last_educational_qualifications.Length > 0)
            {
                
                // اسم الملف بدون الامتداد + استبدال المسافات
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.Last_educational_qualifications.FileName).Replace(" ", "_");
                // الامتداد
                string extension = Path.GetExtension(request.Last_educational_qualifications.FileName).ToLower();
                // التاريخ + الساعة والدقيقة
                string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                // تركيب الاسم الجديد
                string FileName = $"{fileNameWithoutExt}_{today}{extension}";

                var path = Path.Combine(_filesPath, FileName);
                using var stream = File.Create(path);
                await request.Last_educational_qualifications.CopyToAsync(stream, cancellationToken);
                student.Last_educational_qualification = FileName;
            }
            //save medical_reports
            if (request.Medical_reports != null && request.Medical_reports.Length > 0)
            {
                
                // اسم الملف بدون الامتداد + استبدال المسافات
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.Medical_reports.FileName).Replace(" ", "_");
                // الامتداد
                string extension = Path.GetExtension(request.Medical_reports.FileName).ToLower();
                // التاريخ + الساعة والدقيقة
                string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                // تركيب الاسم الجديد
                string FileName = $"{fileNameWithoutExt}_{today}{extension}";


                var path = Path.Combine(_filesPath, FileName);
                using var stream = File.Create(path);
                await request.Medical_reports.CopyToAsync(stream, cancellationToken);
                student.Medical_reports = FileName;
            }

            await dbContext.Students.AddAsync(student, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        var error = save.Errors.ToList();
        logger.LogError("User creation failed: {error}", error[0].Description);
        return Result.Failure<bool>(StudentErrors.StudentNotSavedError);
    }

    // display student application form for parent
    public async Task<Result<List<StudentApplication>>> GetStudentApplicationAsync(int parentId, CancellationToken cancellationToken = default)
    {
        var students = await dbContext.Students
            .Include(i => i.Stage)
            .Include(s => s.User)
            .Include(s => s.StudyLevel)
            .Where(s => s.ParentId == parentId && !s.User.EmailConfirmed).ToListAsync(cancellationToken);
        //if (students == null || !students.Any())
        //{
        //    return Result.Failure<List<StudentApplication>>(ParentErrors.NoStudentsFoundError);
        //}
        ////var requests = httpContextAccessor.HttpContext?.Request;
        //  ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{t.User.Photo}"
        var result = students
            .Select(s => new StudentApplication
            {
                Id = s.Id,
                ParentId = s.ParentId,
                Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
                Photo = string.IsNullOrEmpty(s.User.Photo) ? null
                    : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/images/{s.User.Photo}",
                Stage = s.Stage!.Name,
                Study_Level = s.StudyLevel!.Level,

            }).ToList();

        return Result.Success(result);
    }
    // display student application form for parent by studentId
    public async Task<Result<StudentApplicationForm>> GetStudentApplicationFormByIdAsync(int studentId, int parentId, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students
            .Include(s => s.User)
            .Include(s => s.Stage)
            .Include(s => s.StudyLevel)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.ParentId == parentId && !s.User.EmailConfirmed, cancellationToken);
        if (student == null)
        {
            return Result.Failure<StudentApplicationForm>(ParentErrors.StudentNotFoundError);
        }
        var result = student.User.Adapt<StudentApplicationForm>();

        var requests = httpContextAccessor.HttpContext?.Request;
        result.Last_educational_qualifications = string.IsNullOrEmpty(student.Last_educational_qualification) ? null
                    : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/files/{student.Last_educational_qualification}";
        result.PhotoPath = string.IsNullOrEmpty(student.User.Photo) ? null
                    : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/images/{student.User.Photo}";
        result.Medical_report = string.IsNullOrEmpty(student.Medical_reports) ? null
                  : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/files/{student.Medical_reports}";

        result.StageId = student.StageId;
        result.StageName = student.Stage!.Name;
        result.StudyLevelName = student.StudyLevel!.Level;
        result.StudyLevelId = student.StudyLevelId;
        result = student.Adapt(result);
        return Result.Success(result);
    }



    // update student application
    public async Task<Result<bool>> UpdateStudentApplicationAsync(updateStudentApplicationForm request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNullReferenceError);
        }
        // Check if the student exists and parentId matches
        var student = await dbContext.Students
            .Include(s => s.User)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.ParentId, cancellationToken);

        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFound);
        }
        // check parent if exist
        // Add after the student check and before the email validation:

        var parentExists = await dbContext.Parents
            .AnyAsync(p => p.Id == request.ParentId, cancellationToken);

        if (!parentExists)
        {
            return Result.Failure<bool>(ParentErrors.ParentNotFoundError);
        }
 
        // Check if stage exists
        var stageExists = await dbContext.Stages
            .AnyAsync(s => s.Id == request.StageId, cancellationToken);

        if (!stageExists)
        {
            return Result.Failure<bool>(StudentErrors.InvalidStage);
        }

        // Check if study level exists and belongs to the specified stage
        var studyLevelExists = await dbContext.StudyLevels
            .AnyAsync(sl => sl.Id == request.StudyLevelId && sl.StageId == request.StageId, cancellationToken);

        if (!studyLevelExists)
        {
            return Result.Failure<bool>(StudentErrors.InvalidStudyLevel);
        }


        // Check if email is being changed and if new email already exists

        var EmailIsvalid = await dbContext.Users.SingleOrDefaultAsync
            (i => i.Email == request.Email && i.Id != student.UserId , cancellationToken);
        if (EmailIsvalid != null)
            return Result.Failure<bool>(StudentErrors.EmailUnque);

        // cheack  password 

        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(student.User);
            var result = await _userManager.ResetPasswordAsync(student.User, token, request.Password);
            if (!result.Succeeded)
            {
                logger.LogError("Password reset failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return Result.Failure<bool>(UserErrors.PasswordUpdateFailed);
            }   
            student.User.Password = request.Password;

        }


        //save photo
        if (request.PhotoPath != null && request.PhotoPath.Length > 0)
        {
               
            // delete old photo
            
            if (student.User.Photo != null)
            {
                var photoPath = Path.Combine(_imagesPath, student.User.Photo!);
                if (File.Exists(photoPath))
                {
                    File.Delete(photoPath);
                }
            }
            // save new photo
          
            // اسم الملف بدون الامتداد + استبدال المسافات
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.PhotoPath.FileName).Replace(" ", "_");
            // الامتداد
            string extension = Path.GetExtension(request.PhotoPath.FileName).ToLower();
            // التاريخ + الساعة والدقيقة
            string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
            // تركيب الاسم الجديد
            string FileName = $"{fileNameWithoutExt}_{today}{extension}";

            var path = Path.Combine(_imagesPath, FileName);
            if (request.PhotoPath != null)
            {

                using var stream = File.Create(path);
                await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                student.User.Photo = FileName;
            }

        }
        //save last_educational_qualifications
        if (request.Last_educational != null && request.Last_educational.Length > 0)
        {
            // delete old value
            if (student.Last_educational_qualification != null)
            {
                var last_educational = Path.Combine(_filesPath, student.Last_educational_qualification);
                if (File.Exists(last_educational))
                {
                    File.Delete(last_educational);
                }
            }

            // save new value
           
            // اسم الملف بدون الامتداد + استبدال المسافات
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.Last_educational.FileName).Replace(" ", "_");
            // الامتداد
            string extension = Path.GetExtension(request.Last_educational.FileName).ToLower();
            // التاريخ + الساعة والدقيقة
            string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
            // تركيب الاسم الجديد
            string FileName = $"{fileNameWithoutExt}_{today}{extension}";

            var path = Path.Combine(_filesPath,FileName );
            using var stream = File.Create(path);
            await request.Last_educational.CopyToAsync(stream, cancellationToken);
            student.Last_educational_qualification = FileName;
        }

        // save Medical_reportsFile
        if (request.Medical_reportsFile != null && request.Medical_reportsFile.Length > 0)
        {
            // delete old value
            if (student.Medical_reports != null)
            {
                var Medical_reports = Path.Combine(_filesPath, student.Medical_reports);
                if (File.Exists(Medical_reports))
                {
                    File.Delete(Medical_reports);
                }
            }
            // add new value
            
            // اسم الملف بدون الامتداد + استبدال المسافات
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.Medical_reportsFile.FileName).Replace(" ", "_");
            // الامتداد
            string extension = Path.GetExtension(request.Medical_reportsFile.FileName).ToLower();
            // التاريخ + الساعة والدقيقة
            string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
            // تركيب الاسم الجديد
            string FileName = $"{fileNameWithoutExt}_{today}{extension}";

            var path = Path.Combine(_filesPath, FileName);
            using var stream = File.Create(path);
            await request.Medical_reportsFile.CopyToAsync(stream, cancellationToken);
            student.Medical_reports = FileName;
        }


        // Update the student's user information
        student.User = request.Adapt(student.User);
        student.User.UserName = request.Email; // Update UserName to match Email

        student = request.Adapt(student);
        student.StageId = request.StageId;
        student.StudyLevelId = request.StudyLevelId;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);

    }



    // display student information
    public async Task<Result<StudentInfo>> StudentInfoAsync( int studnetId, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students
         .Include(s => s.User)
         .AsNoTracking()
         .SingleOrDefaultAsync(i => i.Id == studnetId, cancellationToken);

        // التحقق من وجود الطالب
        if (student == null)
        {
            return Result.Failure<StudentInfo>(StudentErrors.StudentNotFound);
        }

        // التحقق من وجود بيانات المستخدم
        if (student.User == null)
        {
            return Result.Failure<StudentInfo>(UserErrors.UserNotFoundError);
        }

        var result = student.User.Adapt<StudentInfo>();

        // بناء رابط الصورة بشكل آمن
        if (!string.IsNullOrEmpty(student.User.Photo))
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext != null && httpContext.Request != null)
            {
                result.Photo = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/images/{student.User.Photo}";
            }
        }

        return Result.Success(result);
    }


    public async Task<Result<bool>> UpdateStudentAsync(UpdateStudent request, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students
            .Include(s => s.User)
            .SingleOrDefaultAsync(s => s.Id == request.Id, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFound);
        }

        // Check if email is being changed and if new email already exists
        if (student.User!.Email != request.Email)
        {
            var EmailIsvalid = await dbContext.Users
             .SingleOrDefaultAsync(i => i.Email == request.Email && i.Id != student.UserId, cancellationToken);
            if (EmailIsvalid != null)
            {
                return Result.Failure<bool>(StudentErrors.EmailUnque);
            }
        }



            
        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(student.User);
            var result = await _userManager.ResetPasswordAsync(student.User, token, request.Password);
            if (!result.Succeeded)
            {
                logger.LogError("Password reset failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return Result.Failure<bool>(UserErrors.PasswordUpdateFailed);
            }
            student.User.Password = request.Password;

        }

        var photo = student.User.Photo;
        student = request.Adapt(student);
        student.User.Email = request.Email;
        student.User.UserName = request.Email; // Update UserName to match Email
        student.User.FirstName = request.FirstName;
        student.User.Country = request.Country;
        student.User.Governorate = request.Governorate;
        // Save photo if provided
        if (request.PhotoPath != null && request.PhotoPath.Length > 0)
        {
            try
            {
                if (student.User.Photo != null)
                   {
                    // delete old photo
                     var oldPath = Path.Combine(_imagesPath, student.User.Photo!);
                    if (File.Exists(oldPath))
                    {
                        File.Delete(oldPath);
                    }
                  }
               
              

                // اسم الملف بدون الامتداد + استبدال المسافات
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(request.PhotoPath.FileName).Replace(" ", "_");
                // الامتداد
                string extension = Path.GetExtension(request.PhotoPath.FileName).ToLower();
                // التاريخ + الساعة والدقيقة
                string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                // تركيب الاسم الجديد
                string FileName = $"{fileNameWithoutExt}_{today}{extension}";

                var path = Path.Combine(_imagesPath, FileName);
                using var stream = File.Create(path);
                await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                student.User.Photo = FileName;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error uploading user photo");
                // Clean up user if photo upload fails
                return Result.Failure<bool>(UserErrors.PhotoUploadError);
            }
        }
        else
        {
            student.User.Photo = photo; // Keep the old photo if no new one is provided
        }
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // Delete method for Student

    public async Task<Result<bool>> DeleteStudentAsync(int StudentId ,int parentId , CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students.Include(s => s.User)
            .SingleOrDefaultAsync(s => s.Id == StudentId && !s.User.EmailConfirmed, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFound);
        }
        // Check if the student belongs to the parent
        if (student.ParentId != parentId)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFound);
        }
        try
        {
            // Delete the photo if it exists
            if (!string.IsNullOrEmpty(student.User.Photo))
            {
                var photoPath = Path.Combine(_imagesPath, student.User.Photo);
                if (File.Exists(photoPath))
                {
                    File.Delete(photoPath);
                }
            }
            // Delete the last educational qualification file if it exists
            if (!string.IsNullOrEmpty(student.Last_educational_qualification))
            {
                var lastEduPath = Path.Combine(_filesPath, student.Last_educational_qualification);
                if (File.Exists(lastEduPath))
                {
                    File.Delete(lastEduPath);
                }
            }
            // Delete the medical reports file if it exists
            if (!string.IsNullOrEmpty(student.Medical_reports))
            {
                var medicalPath = Path.Combine(_filesPath, student.Medical_reports);
                if (File.Exists(medicalPath))
                {
                    File.Delete(medicalPath);
                }
            }
            // Remove the student from the database
            dbContext.Students.Remove(student);
            await dbContext.SaveChangesAsync(cancellationToken);
            // Delete the user
            if (student.User != null)
            {

                var result = await _userManager.DeleteAsync(student.User);
                if (!result.Succeeded)
                {
                    return Result.Failure<bool>(StudentErrors.StudentDeleteError);
                }
            }

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            //logger.LogError(ex, "Error deleting student with ID {Id}", StudentId);
            return Result.Failure<bool>(StudentErrors.StudentDeleteError);
        }
    }
    // student profile
    public async Task<Result<StudentProfile>> GetStudentProfileAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students
            .Include(s => s.User)
            .Include(s => s.Parent)
               .ThenInclude(p => p!.User)
            .Include(s => s.Plan)
            .Include(s => s.StudyLevel)
            .Include(s => s.Stage)
            .Include(s => s.school_Class)
            .Include(s => s.Semester)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        if (student == null)
            return Result.Failure<StudentProfile>(StudentErrors.StudentNotFound);

        var profile = new StudentProfile
        {
            Last_educational_qualification = string.IsNullOrEmpty(student.Last_educational_qualification) ? null
                : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/files/{student.Last_educational_qualification}",
            Medical_reports = string.IsNullOrEmpty(student.Medical_reports) ? null
                : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/files/{student.Medical_reports}",
            Photo = string.IsNullOrEmpty(student.User.Photo) ? null
                : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/images/{student.User.Photo}",
            Phone_Number = student.Phone_Number,
            IsDisabled = student.IsDisabled,
            Email = student.User.Email,
            Password = student.User.Password,
            FullName = $"{student.User.FirstName} {student.User.SecondName} {(student.User.ThirdName ?? string.Empty)}".Trim(),
            BirthDate = student.User.BirthDate ?? default,
            SSN = student.User.SSN,
            IsPayed = student.IsPayed,
            Country = student.User.Country,
            Governorate = student.User.Governorate,
            Gender = student.User.Gender,
            ParentId = student.ParentId,
            ParentName = student.Parent != null ? $"{student.Parent.User?.FirstName} {student.Parent.User?.SecondName}" : null,
            Plan = student.Plan?.Name,
            planId = student.Plan?.Id,
            StudyLevel = student.StudyLevel?.Level,
            Stage = student.Stage?.Name,
            School_ClassId = student.School_ClassId,
            school_Class = student.school_Class?.Name,
            Semester = student.Semester?.Name,
            SemesterId = student.SemesterId
        };

        return Result.Success(profile);
    }


    // Get student schedule in onlin  plan by studentId 
    public async Task<Result<classSchedule>> GetStudentScheduleAsync( int studentId  , CancellationToken cancellationToken = default)
    {
       
        var student = await dbContext.Students
            .Include(s => s.StudentCourses)
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == studentId && s.School_ClassId != null 
                                 && s.StudentCourses.Any() && s.ScheduleTimeId != null 
                                 && s.StudyLevelId != null && s.SemesterId != null
                                 && s.IsPayed , cancellationToken);
            
        if (student == null)
            return Result.Success(new classSchedule());
 
        var StudentCourses = student.StudentCourses
            .Where(sc => sc.IsPayed )
            .Select(sc => sc.CourseId )
            .ToList();

        if (StudentCourses.Count == 0)
            return Result.Success(new classSchedule());



        var schedule = await dbContext.AcademicSchedules
         .Include(s => s.scheduleDayes)
             .ThenInclude(stc => stc.ScheduleTeacherCourses)
                 .ThenInclude(t => t.Teacher)
                   .ThenInclude(i => i.User)
         .Include(s => s.scheduleDayes)
             .ThenInclude(stc => stc.ScheduleTeacherCourses)
                .ThenInclude(stc => stc.Course)
                     .Include(s => s.StudyLevel)
         .Include(s => s.scheduleTime)
         .Include(s => s.Semester)
         .Include(i => i.AcademicYear)
         .AsNoTracking()
         .FirstOrDefaultAsync(s => s.StudyLevelId == student.StudyLevelId
                           && s.SemesterId == student.SemesterId && s.AcademicYear.IsCurrent == true
                           && s.ScheduleTimeId == student.ScheduleTimeId, cancellationToken);

        if (schedule == null)
            return Result.Success(new classSchedule());

        var result = new classSchedule
        {
            Id = schedule.Id,
            Name = schedule.Name,
            StudyLevel = schedule.StudyLevel!.Level,
            Semester = schedule.Semester!.Name,
            ScheduleTime = schedule.scheduleTime!.Name,
            ScheduleTimeId = schedule.ScheduleTimeId,
            scheduleDayes = schedule.scheduleDayes
               // .OrderBy(sd => sd.DayName)
                .Select(sd => new ScheduleDayesDto
                {
                    Id = sd.Id,
                    DayName = sd.DayName,
                    Lectures = sd.ScheduleTeacherCourses
                        .Where(c => StudentCourses.Contains(c.CourseId))
                        .OrderBy(stc => stc.StartTime)
                        .Select(stc => new ScheduleDetails
                        {
                            Id = stc.Id,
                            TeacherName = $"{stc.Teacher!.User.FirstName} {stc.Teacher.User.SecondName}",
                            TeacherId = stc.TeacherId,
                            CourseName = stc.Course!.Name,
                            StartTime = stc.StartTime,
                            EndTime = stc.EndTime,
                            Duration = stc.Duration,
                            IsActive = stc.IsActive,
                            LectureLink = stc.LectureLink
                        }).ToList()
                }).ToList(),

        };

        return Result.Success(result);

    }

    // get Student Study level and semester by studentId
    public async Task<Result<StudyLevelAndSemesterDto>> GetStudentStudyLevelAndSemesterAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students
            .Include(s => s.StudyLevel)
            .Include(s => s.Semester)
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
            return Result.Failure<StudyLevelAndSemesterDto>(StudentErrors.StudentNotFound);
        var result = new StudyLevelAndSemesterDto
        {
            StudyLevelId = student.StudyLevelId,
            StudyLevel = student.StudyLevel?.Level,
            SemesterId = student.SemesterId ,
            Semester = student.Semester?.Name
        };
        return Result.Success(result);
    }


    // Unenroll student from course
    //public async Task<Result<bool>> UnenrollStudentFromCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    //{
    //    var student = await dbContext.Students
    //        .Include(s => s.StudentCourses)
    //        .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
    //    if (student == null)
    //    {
    //        return Result.Failure<bool>(StudentErrors.StudentNotFound);
    //    }
    //    var studentCourse = student.StudentCourses.SingleOrDefault(sc => sc.CourseId == courseId);
    //    if (studentCourse == null)
    //    {
    //        return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInCourse);
    //    }
    //    dbContext.StudentCourses.Remove(studentCourse);
    //    await dbContext.SaveChangesAsync(cancellationToken);
    //    return Result.Success(true);
    //}

    //public async Task<ScheduleResponseDto> GetStudentCoursesSchedule(int studentId, DateOnly? date = null , CancellationToken cancellationToken = default)
    //{
    //    // Use current date if not provided
    //    var queryDate = date ?? DateOnly.FromDateTime(DateTime.Now);

    //    // Get all courses the student is registered in with their teachers
    //    var studentCourses = await dbContext.StudentCourses
    //        .Include(sc => sc.Course)
    //        .Include(sc => sc.Teacher)
    //        .ThenInclude(t => t.User)
    //        .Where(sc => sc.StudentId == studentId &&
    //                    sc.IsPayed &&
    //                    sc.TeacherId != null)
    //        .Select(sc => new
    //        {
    //            CourseId = sc.CourseId,
    //            TeacherId = sc.TeacherId.Value,
    //            CourseName = sc.Course.Name,
    //            TeacherName = sc.Teacher.User.FirstName + " " + sc.Teacher.User.SecondName,
    //        })
    //        .ToListAsync(cancellationToken);
    //    if (studentCourses == null || !studentCourses.Any())
    //    {
    //        return new ScheduleResponseDto
    //        {
    //            Name = "No Courses",
    //            Date = queryDate.ToString("yyyy-MM-dd"),
    //            Lectures = new List<LectureDto>()
    //        };
    //    }

    //    var schedule = new ScheduleResponseDto() ;

    //    foreach (var pair in studentCourses)
    //    {


    //        // Get the earliest schedule for this course-teacher pair on the query date
    //        var courseSchedule = await dbContext.ScheduleTeacherCourses
    //            .Include(stc => stc.Schedule)
    //             .ThenInclude(i => i.School_Class)
    //            .Include(stc => stc.Course)
    //               .ThenInclude(c => c.CourseDetails)
    //            .Include(stc => stc.Teacher)
    //            .ThenInclude(t => t.User)
    //            .Where(stc => stc.CourseId == pair.CourseId &&
    //                        stc.TeacherId == pair.TeacherId &&
    //                        stc.Schedule.Date == queryDate)
    //            .OrderBy(stc => stc.StartTime)
    //            .Select(s => new LectureDto
    //            {
    //                Id = s.Id,
    //                TeacherName = s.Teacher.User.FirstName + " " + s.Teacher.User.SecondName,
    //                CourseName = s.Course.Name,
    //                StartTime = s.StartTime.ToString(@"hh\:mm"),
    //                EndTime = s.EndTime.ToString(@"hh\:mm"),
    //                Duration = (s.EndTime - s.StartTime).ToString(@"hh\:mm")
    //            }).ToListAsync(cancellationToken);

    //        if (courseSchedule != null)
    //        {
    //            var studentCourseInfo = studentCourses.FirstOrDefault(sc =>
    //                sc.CourseId == pair.CourseId && sc.TeacherId == pair.TeacherId);

    //            schedule.Add(new StudentScheduleDto
    //            {
    //                Date = courseSchedule.Schedule.Date,
    //                CourseName = studentCourseInfo?.CourseName ?? courseSchedule.Course.Name,
    //                TeacherName = studentCourseInfo?.TeacherName ??
    //                               courseSchedule.Teacher.User.FirstName + " " + courseSchedule.Teacher.User.SecondName,
    //                StartTime = courseSchedule.StartTime,
    //                EndTime = courseSchedule.EndTime,
    //                Class = courseSchedule.Schedule.School_Class.Name

    //            });
    //        }
    //    }
    //}


}
//public class ScheduleResponseDto
//{
//    public string Name { get; set; }
//    public string Date { get; set; } // تاريخ الجدول
//    public List<LectureDto> Lectures { get; set; } = new List<LectureDto>();
//}

//public class LectureDto
//{
//    public int Id { get; set; }
//    public string TeacherName { get; set; }
//    public string CourseName { get; set; }
//    public string StartTime { get; set; }
//    public string EndTime { get; set; }
//    public string Duration { get; set; }
//}