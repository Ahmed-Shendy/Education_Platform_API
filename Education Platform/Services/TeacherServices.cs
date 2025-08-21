using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Shared;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.Teacher;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Education_Platform.Services;

public class TeacherServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment webHostEnvironment,
     ILogger<TeacherServices> logger) : ITeacherServices
{
    private readonly ApplicationDbContext dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
    private readonly ILogger<TeacherServices> logger = logger;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly string _imagesPath = $"{webHostEnvironment.WebRootPath}/images";
    private readonly string _filesPath = $"{webHostEnvironment.WebRootPath}/files";


    // Method to create a teacher
    public async Task<Result<bool>> CreateTeacherAsync(CreateTeacher request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNullReferenceError);
        }

        var emailIsValid = await dbContext.Users.SingleOrDefaultAsync(i => i.Email == request.Email);
        if (emailIsValid != null)
            return Result.Failure<bool>(UserErrors.EmailUnque);

        var user = request.Adapt<User>();
        user.UserName = request.Email;
        user.EmailConfirmed = true;
        var save = await _userManager.CreateAsync(user, user.Password);
        if (save.Succeeded)
        {
            // Add Roles to user
            await _userManager.AddToRoleAsync(user, DefaultRoles.Teacher);

            var teacher = request.Adapt<Teacher>();
            teacher.UserId = user.Id;
            // Save photo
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
            // Save CV
            if (request.CVPath != null && request.CVPath.Length > 0)
            {
                try
                {
                    var cvPath = Path.Combine(_filesPath, request.CVPath.FileName);
                    using var cvStream = File.Create(cvPath);
                    await request.CVPath.CopyToAsync(cvStream, cancellationToken);
                    teacher.CV = request.CVPath.FileName;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error uploading user cv");
                    // Clean up user if photo upload fails
                    await _userManager.DeleteAsync(user);
                    return Result.Failure<bool>(UserErrors.PhotoUploadError);
                }
            }
            // Save birth certificate
            if (request.BirthCertificate != null && request.BirthCertificate.Length > 0)
            {
                try
                {
                    var birthCertPath = Path.Combine(_filesPath, request.BirthCertificate.FileName);
                    using var birthCertStream = File.Create(birthCertPath);
                    await request.BirthCertificate.CopyToAsync(birthCertStream, cancellationToken);
                    teacher.BirthCertificate = request.BirthCertificate.FileName;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error uploading user birthCertPath");
                    // Clean up user if photo upload fails
                    await _userManager.DeleteAsync(user);
                    return Result.Failure<bool>(UserErrors.PhotoUploadError);
                }
            }
           
            //save Teacher Phones
            if (request.Phones is { Count: > 0 } )
            {
                //var phones = request.Phones
                //    .Select(phone => new TeacherPhone
                //    {
                //        PhoneNumber = phone,
                //        TeacherId = teacher.Id
                //    })
                //    .ToList();
                //await dbContext.TeacherPhones.AddRangeAsync(phones, cancellationToken);
                //await dbContext.SaveChangesAsync(cancellationToken);
             
                teacher.TeacherPhones = request.Phones
                    .Select(phone => new TeacherPhone
                    {
                        PhoneNumber = phone,
                        TeacherId = teacher.Id
                    }).ToList();

            }

            // save teacher to database
            await dbContext.Teachers.AddAsync(teacher, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        var error = save.Errors.ToList();
        logger.LogError("User creation failed: {error}", error[0].Description);
        return Result.Failure<bool>(UserErrors.NotSavedError);
    }
    // method to update a teacher
    public async Task<Result<bool>> UpdateTeacherAsync(UpdateTeacher request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNullReferenceError);
        }
        var teacher = await dbContext.Teachers.Include(t => t.User).Include(p => p.TeacherPhones)
            .SingleOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (teacher == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }

        // Check if email is being changed and if new email already exists
        if (teacher.User!.Email != request.Email)
        {
            var emailExists = await dbContext.Users
            .AnyAsync(u => u.Email == request.Email && u.Id != teacher.UserId, cancellationToken);
            if (emailExists)
            {
                return Result.Failure<bool>(UserErrors.EmailUnque);
            }
        }
       

        //var token = await _userManager.GeneratePasswordResetTokenAsync(teacher.User!);
        //// إعادة تعيين كلمة المرور باستخدام Token
        //var result = await _userManager.ResetPasswordAsync(teacher.User!, token, request.Password);
        //if (!result.Succeeded)
        //    return Result.Failure<bool>(StudentErrors.StudentNotSavedError);



        // Update password if provided
        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(teacher.User);
            var result = await _userManager.ResetPasswordAsync(teacher.User, token, request.Password);
            if (!result.Succeeded)
            {
                logger.LogError("Password reset failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return Result.Failure<bool>(UserErrors.PasswordUpdateFailed);
            }
            teacher.User.Password = request.Password;

        }


        // Update user details
        var Photo = teacher.User.Photo;
        var TeacherCV = teacher.CV;
        teacher = request.Adapt(teacher);
        teacher.User!.Email = request.Email;
        teacher.User.UserName = request.Email; // Update UserName to match Email
        // Update photo if provided
        if (request.PhotoPath != null && request.PhotoPath.Length > 0)
        {
            // Delete old photo if exists
            var oldPhotoPath = Path.Combine(_imagesPath, teacher.User.Photo!);
            if (File.Exists(oldPhotoPath))
            {
                File.Delete(oldPhotoPath);
            }
            var path = Path.Combine(_imagesPath, request.PhotoPath.FileName);
            using var stream = File.Create(path);
            await request.PhotoPath.CopyToAsync(stream, cancellationToken);
            teacher.User.Photo = request.PhotoPath.FileName;
        }
        else
        {
            // If no new photo is provided, keep the old one
            teacher.User.Photo = Photo;
        }
        // Update CV if provided
        if (request.CVPath != null && request.CVPath.Length > 0)
        {
            // Delete old CV if exists
            var oldCvPath = Path.Combine(_filesPath, teacher.CV);
            if (File.Exists(oldCvPath))
            {
                File.Delete(oldCvPath);
            }
            var cvPath = Path.Combine(_filesPath, request.CVPath.FileName);
            using var cvStream = File.Create(cvPath);
            await request.CVPath.CopyToAsync(cvStream, cancellationToken);
            teacher.CV = request.CVPath.FileName;
        }
        else
        {
            // If no new CV is provided, keep the old one
            teacher.CV = TeacherCV;
        }
        //save Teacher Phones
        if (request.Phones is { Count: > 0 })
        {
            // Remove existing phones not in the request
            var phonesToRemove = teacher.TeacherPhones
                .Where(p => !request.Phones.Any(rp => rp == p.PhoneNumber))
                .ToList();
            foreach (var phone in phonesToRemove)
            {
                teacher.TeacherPhones.Remove(phone);
            }

            // Add new phones
            foreach (var phone in request.Phones)
            {
                if (!teacher.TeacherPhones.Any(p => p.PhoneNumber == phone))
                {
                    teacher.TeacherPhones.Add(new TeacherPhone
                    {
                       PhoneNumber  = phone,
                        TeacherId = teacher.Id
                    });
                }
            }

            //var phones = request.Phones
            //    .Select(phone => new TeacherPhone
            //    {
            //        PhoneNumber = phone,
            //        TeacherId = teacher.Id
            //    })
            //    .ToList();
            //await dbContext.TeacherPhones.AddRangeAsync(phones, cancellationToken);
            //await dbContext.SaveChangesAsync(cancellationToken);
        }
        dbContext.Teachers.Update(teacher);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Method to delete a teacher by ID
    public async Task<Result<bool>> DeleteTeacherAsync(int id, CancellationToken cancellationToken = default)
    {
        var teacher = await dbContext.Teachers
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (teacher == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }

        try
        {
            // Delete photo if exists
            if (!string.IsNullOrEmpty(teacher.User!.Photo))
            {
                var photoPath = Path.Combine(_imagesPath, teacher.User.Photo);
                if (File.Exists(photoPath))
                {
                    File.Delete(photoPath);
                }
            }
            // Delete CV if exists
            if (!string.IsNullOrEmpty(teacher.CV))
            {
                var cvPath = Path.Combine(_filesPath, teacher.CV);
                if (File.Exists(cvPath))
                {
                    File.Delete(cvPath);
                }
            }
            // Delete teacher phones
            var phones = await dbContext.TeacherPhones
                .Where(p => p.TeacherId == id).ToListAsync(cancellationToken);
            dbContext.TeacherPhones.RemoveRange(phones);

             dbContext.Teachers.Remove(teacher);
            await dbContext.SaveChangesAsync(cancellationToken);

            // Delete user account
            if (teacher.User != null)
            {
                var userResult = await _userManager.DeleteAsync(teacher.User!);
                if (!userResult.Succeeded)
                    return Result.Failure<bool>(UserErrors.NotDeletedError);
            }
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting teacher with ID {Id}", id);
            return Result.Failure<bool>(UserErrors.UserDeleteError);
        }
    }

    // Adds a teacher to a school class
    public async Task<Result<bool>> AddTeacherToSchoolClassAsync(int teacherId, int schoolClassId,int courseId , CancellationToken cancellationToken = default)
    {
        //// Check if teacher exists
        //var teacher = await dbContext.Teachers.FindAsync(teacherId, cancellationToken);
        //if (teacher == null)
        //    return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);

        //// Check if class exists
        //var schoolClass = await dbContext.school_Classes.FindAsync(schoolClassId, cancellationToken);
        //if (schoolClass == null)
        //    return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);


 
        // Check if already assigned
        var exists = await dbContext.TeacherCourses
            .SingleOrDefaultAsync(tc => tc.TeacherId == teacherId &&  tc.School_ClassId == schoolClassId &&  tc.CourseId == courseId, cancellationToken);

        if (exists != null )
            return Result.Failure<bool>(TeacherErrors.TeacherAlreadyAssignedThisCourseToClassError);
     

        // Create assignment
        var assignment = new TeacherCourse
        {
            TeacherId = teacherId,
            School_ClassId = schoolClassId,
            CourseId = courseId,
        };
        await dbContext.TeacherCourses.AddAsync(assignment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }

    // teacher Profile 
    // Display teacher profile by teacherId
    public async Task<Result<TeacherProfile>> GetTeacherProfileAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var teacher = await dbContext.Teachers
            .Include(t => t.User)
            .Include(t => t.TeacherPhones)
            .Include(t => t.discount_Code)
            .Include(t => t.TeacherStudyLevels)
                .ThenInclude(tsl => tsl.StudyLevel)
            .Include(t => t.TeacherCourses)
                .ThenInclude(tc => tc.School_Class)
            .Include(t => t.TeacherCourses)
                .ThenInclude(tc => tc.Course)
                  .ThenInclude(i => i.CoursesPlans)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == teacherId, cancellationToken);

        if (teacher == null || teacher.User == null)
            return Result.Failure<TeacherProfile>(TeacherErrors.TeacherNotFoundError);

        var request = dbContext.Database.GetDbConnection().ConnectionString; // For file URLs, use IHttpContextAccessor if needed
        
        var Link = _httpContextAccessor.HttpContext?.Request;

        var teacherProfile = new TeacherProfile
        {
            Email = teacher.User.Email,
            Password = teacher.User.Password,
            FullName = $"{teacher.User.FirstName} {teacher.User.SecondName} {(teacher.User.ThirdName ?? string.Empty)}".Trim(),
            BirthDate = teacher.User.BirthDate,
            SSN = teacher.User.SSN,
            Country = teacher.User.Country,
            Governorate = teacher.User.Governorate,
            Photo = string.IsNullOrEmpty(teacher.User.Photo) ? null :
                                        $"{Link!.Scheme}://{Link.Host}/GetStaticFiles/images/{teacher.User.Photo}",
            Gender = teacher.User.Gender,
            Status = teacher.Status,
            BirthCertificate = $"{Link!.Scheme}://{Link.Host}/GetStaticFiles/files/{teacher.BirthCertificate}",
            CV = $"{Link!.Scheme}://{Link.Host}/GetStaticFiles/files/{teacher.CV}",
            Employer = teacher.Employer,
            teacher_Discount_Code = teacher.discount_Code != null ? new Teacher_Discount_Code
            {
                discount_Code = teacher.discount_Code.Code,
                IsActive = teacher.discount_Code.IsActive,
                Profit_Percentage = teacher.discount_Code.Profit_Percentage,
                Current_Uses = teacher.discount_Code.Current_Uses,
                total_Profit = teacher.discount_Code.total_Profit
            } : null,
            TeacherPhones = teacher.TeacherPhones.Select(tp => tp.PhoneNumber).ToList(),
            //RecourdedsCourses = teacher.TeacherCourses.Where( c => c.School_ClassId == null && c.Course.CoursesPlans.Any(i => i.PlanId == 1))
            //               .Select(i => new TeacherCoursesRecourded
            //               {
            //                   Id = i.CourseId,
            //                   CourseName = i.Course.Name,
            //               }).ToList(),
            teaherAndSchoolClasses = teacher.TeacherStudyLevels
                .Select(tsl => new TeacherStudyLvelandClasses
                {
                    studyLevelId = tsl.StudyLevelId,
                    levelName = tsl.StudyLevel.Level,
                    _School_Classes = teacher.TeacherCourses
                        .Where(sc => sc.School_ClassId != null &&  sc.School_Class?.StudyLevelId == tsl.StudyLevelId )
                        .Select(sc => new Display_School_Class
                        {
                            Id = sc.School_Class!.Id,
                            Name = sc.School_Class.Name
                        }).ToList()
                }).OrderBy(p =>p.levelName).ToList()


        };

        return Result.Success(teacherProfile);
    }
    // Get All courses for teacher in school class
    public async Task<Result<List<TeacherCoursesRecourded>>> GetCoursesForTeacherInSchoolClassAsync(int teacherId, int schoolClassId, CancellationToken cancellationToken = default)
    {

        // check if teacher exists and is assigned to the school class

        var courses = await dbContext.TeacherCourses
             .Include(i => i.Course)
               
             .AsNoTracking()
             .Where(t => t.TeacherId == teacherId && t.School_ClassId == schoolClassId)
             .Select(i => new TeacherCoursesRecourded
             {
                 CourseName = i.Course.Name,
                 Id = i.CourseId,
             }).ToListAsync(cancellationToken);

        return Result.Success(courses);
    }
    // Get all Recorded courses for Teacher 
    public async Task<List<TeacherCoursesInStudyLevel>> TeacherAllRecordedCourses(int teacherId, CancellationToken cancellationToken = default)
    {
        //var result = dbContext.StudyLevels
        //     .Select(studyLevel => new TeacherCoursesInStudyLevel
        //     {
        //         StudyLevel = studyLevel.Level,
        //         teacherCourses = studyLevel.Courses
        //             .Where(course => course.TeacherCourses
        //                 .Any(tc => tc.TeacherId == teacherId && tc.School_ClassId == null))
        //             .Select(course => new TeacherCoursesRecourded
        //             {
        //                 Id = course.Id,
        //                 CourseName = course.Name,
        //                 AcademicYear = $"{}"         // Assuming you want the AcademicYear ID as a string
        //             }).ToList()
        //     }).ToList();

        var result = await dbContext.TeacherCourses
            .Include ( i=> i.Course) .ThenInclude(i=> i.StudyLevel)
            .Include(i => i.Course).ThenInclude(i => i.AcademicYear)
            .Include(i => i.Course).ThenInclude(i => i.CoursesPlans)
        .Where(tc => tc.TeacherId == teacherId && tc.School_ClassId == null
                     && tc.Course.CoursesPlans.Any(p => p.PlanId == 1) )
        .Select(tc => new
        {
            tc.Course.StudyLevel,
            TeacherCourse = new TeacherCoursesRecourded
            {
                Id = tc.Course.Id,
                CourseName = tc.Course.Name,
                AcademicYear = tc.Course.AcademicYear != null ? tc.Course.AcademicYear.StartDate.Year + " - " + tc.Course.AcademicYear.EndDate.Year : null
            }
        })
        .OrderBy(x => x.StudyLevel.Level )//.ThenByDescending(i => i.TeacherCourse.AcademicYear)
        .GroupBy(x => x.StudyLevel.Level)
        .Select(g => new TeacherCoursesInStudyLevel
        {
            StudyLevel = g.Key,
            teacherCourses = g.Select(x => x.TeacherCourse).ToList()
        })
        .ToListAsync(cancellationToken);

        return  result;
    }

    // Get Teacher Schedule by teacherId and Data
    public async Task<Result<classSchedule>> GetTeacherScheduleAsync(int teacherId, DateOnly? date = null, CancellationToken cancellationToken = default)
    {

        // Use today's date if no date is provided
        var scheduleDate = date ?? DateOnly.FromDateTime(DateTime.Now);


        // Check if teacher exists
        var teacher = await dbContext.Teachers.FindAsync(teacherId, cancellationToken);
        if (teacher == null)
            return Result.Failure<classSchedule>(TeacherErrors.TeacherNotFoundError);

        // Get schedule for the teacher on the specified date
        var schedule = await dbContext.AcademicSchedules
            .Include(stc => stc.School_Class)
            .Include(stc => stc.ScheduleTeacherCourses)
                .ThenInclude(stc => stc.Course)
            .SingleOrDefaultAsync(stc => stc.ScheduleTeacherCourses.Any(s => s.TeacherId == teacherId)
                                     && stc.Date == scheduleDate, cancellationToken);

        if (schedule == null)
            return Result.Success(new classSchedule());

        var classSchedule = new classSchedule
        {
            Id = schedule.Id,
            Name = schedule.Name,
            Date = schedule.Date,
            Lectures = schedule.ScheduleTeacherCourses.Select(stc => new ScheduleDetails
            {
                Id = stc.Id,
                CourseName = stc.Course.Name,
                ClassName = schedule.School_Class != null ? schedule.School_Class.Name : null,
                StartTime = stc.StartTime,
                EndTime = stc.EndTime,
                Duration = stc.Duration,     // (stc.EndTime - stc.StartTime),
                LectureLink = stc.LectureLink,
                IsActive = stc.IsActive
            }).OrderBy(l => l.StartTime).ToList()
        };

        return Result.Success(classSchedule);
    }

    // Start a new lecture for a teacher
    public async Task<Result<bool>> StartLectureAsync(StartLec request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNullReferenceError);
        }
        //// Check if teacher exists
        //var teacher = await dbContext.Teachers.FindAsync(request.TeacherId, cancellationToken);
        //if (teacher == null)
        //    return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        //// Check if course exists
        //var course = await dbContext.Courses.FindAsync(request.CourseId, cancellationToken);
        //if (course == null)
        //    return Result.Failure<bool>(CourseErrors.CourseNotFoundError);


        // Check if schedule exists
        var schedule = await dbContext.ScheduleTeacherCourses
            .SingleOrDefaultAsync(s => s.Id == request.LecId , cancellationToken);

        if (schedule == null)
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleNotFoundError);
        if (schedule.IsActive == true)
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleAlreadyActiveError);

        // Add lecture to the schedule
        schedule.IsActive = true;
        schedule.LectureLink = request.LectureLink;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }


}
