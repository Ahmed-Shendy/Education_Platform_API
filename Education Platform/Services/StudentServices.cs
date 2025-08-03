using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Hangfire;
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
     ILogger<StudentServices> logger) : IstudentServices
{
    private readonly ApplicationDbContext dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
    private readonly IEmailService emailService = emailService;
    private readonly ILogger<StudentServices> logger = logger;
    private readonly string _imagesPath = $"{webHostEnvironment.WebRootPath}/images";
    private readonly string _filesPath = $"{webHostEnvironment.WebRootPath}/files";


    public async Task<Result<bool>> CreateStudentAsync(CreateStudent request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNullReferenceError);
        }
        var EmailIsvalid = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == request.Email);
        if (EmailIsvalid != null)
            return Result.Failure<bool>(StudentErrors.EmailUnque);
        

        var user = request.Adapt<User>();
        user.UserName = request.Email; 
        user.EmailConfirmed = false;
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
           
            //save photo
            if (request.PhotoPath != null && request.PhotoPath.Length > 0)
            {
                try
                {
                    var path = Path.Combine(_imagesPath, request.PhotoPath.FileName);
                    if (request.PhotoPath != null)
                    {
                        using var stream = File.Create(path);
                        await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                       user.Photo = request.PhotoPath.FileName;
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
                var path = Path.Combine(_filesPath, request.Last_educational_qualifications.FileName);
                using var stream = File.Create(path);
                await request.Last_educational_qualifications.CopyToAsync(stream, cancellationToken);
                student.Last_educational_qualification = request.Last_educational_qualifications.FileName;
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
        var EmailIsvalid = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == request.Email);
        if (EmailIsvalid != null)
            return Result.Failure<bool>(StudentErrors.EmailUnque);
        

        var user = request.Adapt<User>();
        user.UserName = request.Email; 
        user.EmailConfirmed = false;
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
            //save photo
            if (request.PhotoPath != null && request.PhotoPath.Length > 0)
            {
                try
                {
                    var path = Path.Combine(_imagesPath, request.PhotoPath.FileName);
                    if (request.PhotoPath != null)
                    {
                        using var stream = File.Create(path);
                        await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                        user.Photo = request.PhotoPath.FileName;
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
                var path = Path.Combine(_filesPath, request.Last_educational_qualifications.FileName);
                using var stream = File.Create(path);
                await request.Last_educational_qualifications.CopyToAsync(stream, cancellationToken);
                student.Last_educational_qualification = request.Last_educational_qualifications.FileName;
            }
            //save medical_reports
            if (request.Medical_reports != null && request.Medical_reports.Length > 0)
            {
                var path = Path.Combine(_filesPath, request.Medical_reports.FileName);
                using var stream = File.Create(path);
                await request.Medical_reports.CopyToAsync(stream, cancellationToken);
                student.Medical_reports = request.Medical_reports.FileName;
            }

            await dbContext.Students.AddAsync(student, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        var error = save.Errors.ToList();
        logger.LogError("User creation failed: {error}", error[0].Description);
        return Result.Failure<bool>(StudentErrors.StudentNotSavedError);
    }
    // display student information
    public async Task<Result<StudentInfo>> StudentInfoAsync( int studnetId, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students.Include(s => s.User)
            .AsNoTracking().SingleOrDefaultAsync(i => i.Id == studnetId);
        var result  = student!.User.Adapt<StudentInfo>();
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


        //var token = await _userManager.GeneratePasswordResetTokenAsync(student.User!);
        //// إعادة تعيين كلمة المرور باستخدام Token
        //var result = await _userManager.ResetPasswordAsync(student.User!, token, request.Password);
        //if (!result.Succeeded)
        //    return Result.Failure<bool>(StudentErrors.StudentNotSavedError);
        // Update password if provided
            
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
        student.User.SecondName = request.SecondName;
        student.User.ThirdName = request.ThirdName;
        student.User.Country = request.Country;
        student.User.Governorate = request.Governorate;
        // Save photo if provided
        if (request.PhotoPath != null && request.PhotoPath.Length > 0)
        {
            try
            {
                var path = Path.Combine(_imagesPath, request.PhotoPath.FileName);
                var oldPath = Path.Combine(_imagesPath, student.User.Photo!);
                if (File.Exists(oldPath))
                {
                    File.Delete(oldPath);
                }
                using var stream = File.Create(path);
                await request.PhotoPath.CopyToAsync(stream, cancellationToken);
                student.User.Photo = request.PhotoPath!.FileName;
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
            .SingleOrDefaultAsync(s => s.Id == StudentId, cancellationToken);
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

    // enroll student in course
    //public async Task<Result<bool>> EnrollStudentInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    //{
    //    var student = await dbContext.Students
    //        .Include(s => s.StudentCourses)
    //        .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
    //    if (student == null)
    //    {
    //        return Result.Failure<bool>(StudentErrors.StudentNotFound);
    //    }
    //    var course = await dbContext.Courses
    //        .SingleOrDefaultAsync(c => c.Id == courseId, cancellationToken);
    //    if (course == null)
    //    {
    //        return Result.Failure<bool>(StudentErrors.CourseNotFound);
    //    }
    //    // Check if the student is already enrolled in the course
    //    if (student.StudentCourses.Any(sc => sc.CourseId == courseId))
    //    {
    //        return Result.Failure<bool>(StudentErrors.StudentAlreadyEnrolledInCourse);
    //    }
    //    var studentCourse = new StudentCourse
    //    {
    //        StudentId = studentId,
    //        CourseId = courseId
    //    };
    //    await dbContext.StudentCourses.AddAsync(studentCourse, cancellationToken);
    //    await dbContext.SaveChangesAsync(cancellationToken);
    //    return Result.Success(true);
    //}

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
    // Get Schedule for Student
    //public async Task<Result<List<StudentSchedule>>> GetStudentScheduleAsync(int studentId, CancellationToken cancellationToken = default)
    //{
    //    var student = await dbContext.Students
    //        .Include(s => s.studentSchedules)
    //        .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
    //    if (student == null)
    //    {
    //        return Result.Failure<List<StudentSchedule>>(StudentErrors.StudentNotFound);
    //    }
    //    return Result.Success(student.studentSchedules.ToList());
    //}
    

}
