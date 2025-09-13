
using Azure.Core;
using Education_Platform.Abstractions;
using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Shared;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.Teacher;
using Education_Platform.Models;
using Education_Platform.Pagnations;
using Education_Platform.Services.IServices;
using Education_Platform.Settings;
using Hangfire;
using Hangfire.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Education_Platform.Services;

public class AdminServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    IWebHostEnvironment webHostEnvironment,
    IValidator<CreateStudentFromExcel> validato,
     IFileValidator fileValidator,
     IHttpContextAccessor httpContextAccessor,
      IEmailService emailService,
    ILogger<AdminServices> logger) : IAdminServices
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
    private readonly IValidator<CreateStudentFromExcel> validato = validato;
    private readonly IFileValidator fileValidator = fileValidator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IEmailService emailService = emailService;
    private readonly ILogger<AdminServices> _logger = logger;
    private readonly string _imagesPath = $"{webHostEnvironment.WebRootPath}/images";
    private readonly string _filesPath = $"{webHostEnvironment.WebRootPath}/files";

    public async Task<Result<bool>> CreateAdminAsync(CreateAdmin request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(UserErrors.userNullReferenceError);
        }

        // Check if email already exists
        var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (emailExists)
        {
            return Result.Failure<bool>(UserErrors.EmailUnque);
        }

        // Create User
        var user = request.Adapt<User>();
        user.UserName = request.Email;
        user.EmailConfirmed = true;

        var createUserResult = await _userManager.CreateAsync(user, request.Password);
        if (!createUserResult.Succeeded)
        {
            _logger.LogError("User creation failed: {Errors}",
                string.Join(", ", createUserResult.Errors.Select(e => e.Description)));
            return Result.Failure<bool>(UserErrors.UserCreationFailed);
        }

        // Create Admin
        var admin = request.Adapt<Admin>();
        admin.UserId = user.Id;
        await _userManager.AddToRoleAsync(user, DefaultRoles.Admin);
        try
        {
            await _dbContext.Admins.AddAsync(admin, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving admin");
            // Clean up user if admin creation fails
            await _userManager.DeleteAsync(user);
            return Result.Failure<bool>(UserErrors.UserCreationFailed);
        }
    }

    // Display Admin information
    public async Task<Result<UpdateAdmin>> GetAdminAsync(int id, CancellationToken cancellationToken = default)
    {
        var admin = await _dbContext.Admins.Include(a => a.User)
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (admin == null)
        {
            return Result.Failure<UpdateAdmin>(UserErrors.UserNotFoundError);
        }
        // Map Admin to UpdateAdmin
        var result = new UpdateAdmin
        {
            Id = admin.Id,
            Email = admin.User!.Email,
            FirstName = admin.User.FirstName,
            SecondName = admin.User.SecondName,
            ThirdName = admin.User.ThirdName,
            Job = admin.Job,
            Phone = admin.Phone,
            Password = admin.User.Password
        };
        return Result.Success(result);
    }


    public async Task<Result<bool>> UpdateAdminAsync(UpdateAdmin request, CancellationToken cancellationToken = default)
    {
        var admin = await _dbContext.Admins
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (admin == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        // Check if email is being changed and if new email already exists
        if (admin.User!.Email != request.Email)
        {
            var emailExists = await _dbContext.Users
                .AnyAsync(u => u.Email == request.Email && u.Id != admin.UserId, cancellationToken);
            if (emailExists)
            {
                return Result.Failure<bool>(UserErrors.EmailUnque);
            }
        }

        // Update password if provided
        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(admin.User);
            var result = await _userManager.ResetPasswordAsync(admin.User, token, request.Password);
            if (!result.Succeeded)
            {
                _logger.LogError("Password reset failed: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return Result.Failure<bool>(UserErrors.PasswordUpdateFailed);
            }
            admin.User.Password = request.Password; // Update password in admin entity
        }

        // Update admin properties
        admin = request.Adapt(admin);
        admin.User!.Email = request.Email;
        admin.User.UserName = request.Email;
        admin.User.FirstName = request.FirstName;
        admin.User.SecondName = request.SecondName;
        admin.User.ThirdName = request.ThirdName;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating admin");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }

    public async Task<Result<bool>> DeleteAdminAsync(int id, CancellationToken cancellationToken = default)
    {
        var admin = await _dbContext.Admins
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (admin == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        try
        {
            // Delete admin first to avoid reference issues
            _dbContext.Admins.Remove(admin);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Then delete user
            if (admin.User != null)
            {
                var result = await _userManager.DeleteAsync(admin.User);
                if (!result.Succeeded)
                {
                    _logger.LogError("User deletion failed: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    return Result.Failure<bool>(UserErrors.UserDeleteError);
                }
            }

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting admin");
            return Result.Failure<bool>(UserErrors.UserDeleteError);
        }
    }
    // add AcademicYear
    public async Task<Result<bool>> CreateAcademicYearAsync(CreateAcademicYear request, CancellationToken cancellationToken = default)
    {
        var academicYear = request.Adapt<AcademicYear>();
        if (academicYear.StartDate >= academicYear.EndDate)
        {
            return Result.Failure<bool>(AcademicYearErrors.StartDateGreaterThanEndDate);
        }
        // Check if the academic year already exists
        var existingAcademicYear = await _dbContext.AcademicYears
            .AnyAsync(ay => ay.StartDate.Year == academicYear.StartDate.Year && ay.EndDate.Year == academicYear.EndDate.Year, cancellationToken);
        if (existingAcademicYear)
        {
            return Result.Failure<bool>(AcademicYearErrors.AcademicYearAlreadyExists);
        }
        // add semesters
        var Addsemesters = new List<AcademicYearSemester>();
        List<int> semesters = await _dbContext.Semesters.Select(i => i.Id).Take(2).ToListAsync(cancellationToken);

        Addsemesters.Add(new AcademicYearSemester
        {
            academicYear = academicYear,
            SemesterId = semesters[0],
        });
        Addsemesters.Add(new AcademicYearSemester
        {
            academicYear = academicYear,
            SemesterId = semesters[1],
        });
        // Disactivate other academic years
        var otherAcademicYears = await _dbContext.AcademicYears
            .ToListAsync(cancellationToken);
        foreach (var otherYear in otherAcademicYears)
        {
            otherYear.IsCurrent = false;
        }
        academicYear.IsCurrent = true; // Set the new academic year as current

        await _dbContext.AcademicYears.AddAsync(academicYear, cancellationToken);
        await _dbContext.academicYearSemesters.AddRangeAsync(Addsemesters, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // delete AcademicYear
    public async Task<Result<bool>> DeleteAcademicYearAsync(int id, CancellationToken cancellationToken = default)
    {
        var academicYear = await _dbContext.AcademicYears
            .Include(ay => ay.academicYearSemesters)
            .FirstOrDefaultAsync(ay => ay.Id == id, cancellationToken);
        if (academicYear == null)
        {
            return Result.Failure<bool>(AcademicYearErrors.AcademicYearNotFoundError);
        }
        try
        {
            _dbContext.AcademicYears.Remove(academicYear);
            _dbContext.academicYearSemesters.RemoveRange(academicYear.academicYearSemesters);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            //  _logger.LogError(ex, "Error deleting academic year");
            return Result.Failure<bool>(AcademicYearErrors.AcademicYearDeleteError);
        }
    }


    // add Stage
    public async Task<Result<bool>> CreateStageAsync(CreateStage request, CancellationToken cancellationToken = default)
    {
        var stage = new Stage
        {
            Name = request.Name,
        };
        await _dbContext.Stages.AddAsync(stage, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // delete Stage
    public async Task<Result<bool>> DeleteStageAsync(int id, CancellationToken cancellationToken = default)
    {
        var stage = await _dbContext.Stages
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (stage == null)
        {
            return Result.Failure<bool>(StageErrors.StageNotFoundError);
        }
        try
        {
            _dbContext.Stages.Remove(stage);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting stage");
            return Result.Failure<bool>(StageErrors.StageDeleteError);
        }
    }



    // delete studyLevel
    public async Task<Result<bool>> DeleteStudyLevelAsync(int id, CancellationToken cancellationToken = default)
    {
        var studyLevel = await _dbContext.StudyLevels
            .FirstOrDefaultAsync(sl => sl.Id == id, cancellationToken);
        if (studyLevel == null)
        {
            return Result.Failure<bool>(StudyLevelErrors.StudyLevelNotFoundError);
        }
        try
        {
            _dbContext.StudyLevels.Remove(studyLevel);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            //  _logger.LogError(ex, "Error deleting study level");
            return Result.Failure<bool>(StudyLevelErrors.StudyLevelDeleteError);
        }
    }


    // add StudyLevel
    public async Task<Result<bool>> CreateStudyLevelAsync(CreateStudyLevel request, CancellationToken cancellationToken = default)
    {
        var studyLevel = new StudyLevel
        {
            Level = request.Name,
            StageId = request.StageId, // Assuming StageId is part of CreateStudyLevel
            MaxStudntNumber = request.MaxStudntNumber
        };
        await _dbContext.StudyLevels.AddAsync(studyLevel, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Update StudyLevel
    public async Task<Result<bool>> UpdateStudyLevelAsync(UpdateStudyLevel request, CancellationToken cancellationToken = default)
    {
        var studyLevel = await _dbContext.StudyLevels
            .Include(sl => sl.School_Classes).ThenInclude(i => i.Students)
            .FirstOrDefaultAsync(sl => sl.Id == request.Id, cancellationToken);
        if (studyLevel == null)
        {
            return Result.Failure<bool>(StudyLevelErrors.StudyLevelNotFoundError);
        }
        // Update properties
        studyLevel.Level = request.Name;

        if (studyLevel.MaxStudntNumber != request.MaxStudntNumber)
        {
            studyLevel.MaxStudntNumber = request.MaxStudntNumber;

            // update school class capacity to new max student count

            var schoolClasses = studyLevel.School_Classes;
            foreach (var schoolClass in schoolClasses)
            {
                if (schoolClass.Students.Count() > request.MaxStudntNumber)
                {
                    return Result.Failure<bool>(StudyLevelErrors.StudyLevelUpdateErrorBecauseClassCapacityLessThanCurrentStudents);
                }

                schoolClass.Capacity = request.MaxStudntNumber;

            }
        }
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            // _logger.LogError(ex, "Error updating study level");
            return Result.Failure<bool>(StudyLevelErrors.StudyLevelUpdateError);
        }
    }
    // add Plan_Levels
    public async Task<Result<bool>> CreatePlan_LevelsAsync(CreatePlan_Levels request, CancellationToken cancellationToken = default)
    {
        var planExists = await _dbContext.plans_Levels
            .AnyAsync(p => p.PlanId == request.PlanId && p.StudylevelId == request.StudyLevelId, cancellationToken);
        if (planExists)
        {
            return Result.Failure<bool>(PlanLevelsErrors.PlanLevelsAlreadyExistsError);
        }

        var planLevels = new Plans_Levels
        {
            PlanId = request.PlanId,
            StudylevelId = request.StudyLevelId,
            Price = request.Price,
            Discount = request.Discount ?? 0,
        };
        await _dbContext.plans_Levels.AddAsync(planLevels, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // update plan_Levels
    public async Task<Result<bool>> UpdatePlan_LevelsAsync(UpdatePlan_Levels request, CancellationToken cancellationToken = default)
    {
        var planLevels = await _dbContext.plans_Levels
            .FirstOrDefaultAsync(pl => pl.PlanId == request.PlanId && pl.StudylevelId == request.StudyLevelId, cancellationToken);
        if (planLevels == null)
        {
            return Result.Failure<bool>(PlanLevelsErrors.PlanLevelsNotFoundError);
        }
        // Update properties
        planLevels.Price = request.Price;
        planLevels.Discount = request.Discount ?? 0; // Assuming Discount is part of UpdatePlan_Levels
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating plan levels");
            return Result.Failure<bool>(PlanLevelsErrors.PlanLevelsUpdateError);
        }
    }



    // add Exam 
    //public async Task<Result<bool>> AddExamAsync(CreateExam request, CancellationToken cancellationToken = default)
    //{
    //    var exam = request.Adapt<Exam>();
    //    exam.Duration = request.EndTime - request.StartTime; // Calculate duration
    //    // save Content if provided
    //    if (request.Content != null && request.Content.Length > 0)
    //    {
    //        try
    //        {
    //            var birthCertPath = Path.Combine(_filesPath, request.Content.FileName);
    //            using var birthCertStream = File.Create(birthCertPath);
    //            await request.Content.CopyToAsync(birthCertStream, cancellationToken);
    //            exam.Content = request.Content.FileName;
    //        }
    //        catch (Exception ex)
    //        {
    //            logger.LogError(ex, "Error uploading Exam");
    //            return Result.Failure<bool>(ExamErrors.ExamNotSave);
    //        }
    //    }
    //    else
    //    {
    //        exam.Content = string.Empty; // Handle case where no content is provided
    //    }
    //    await _dbContext.Exams.AddAsync(exam, cancellationToken);
    //    await _dbContext.SaveChangesAsync(cancellationToken);
    //    return Result.Success(true);
    //}

    //// Update Exam
    //public async Task<Result<bool>> UpdateExamAsync(UpdateExam request, CancellationToken cancellationToken = default)
    //{
    //    var exam = await _dbContext.Exams
    //        .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
    //    if (exam == null)
    //    {
    //        return Result.Failure<bool>(ExamErrors.ExamNotFoundError);
    //    }
    //    // Update properties
    //    var content = exam.Content;
    //    exam = request.Adapt(exam);
    //    exam.Duration = request.EndTime - request.StartTime; // Calculate duration
    //    // save Content if provided
    //    if (request.Content != null && request.Content.Length > 0)
    //    {
    //        try
    //        {
    //            // Delete old file if exists
    //            if (!string.IsNullOrEmpty(exam.Content))
    //            {
    //                var oldFilePath = Path.Combine(_filesPath, exam.Content);
    //                if (File.Exists(oldFilePath))
    //                {
    //                    File.Delete(oldFilePath);
    //                }
    //            }
    //            // Save new file
    //            var birthCertPath = Path.Combine(_filesPath, request.Content.FileName);
    //            using var birthCertStream = File.Create(birthCertPath);
    //            await request.Content.CopyToAsync(birthCertStream, cancellationToken);
    //            exam.Content = request.Content.FileName;
    //        }
    //        catch (Exception ex)
    //        {
    //            logger.LogError(ex, "Error uploading Exam");
    //            return Result.Failure<bool>(ExamErrors.ExamNotSave);
    //        }
    //    }
    //    else
    //    {
    //        exam.Content = content; // Keep old content if no new file is provided
    //    }
    //    try
    //    {
    //        await _dbContext.SaveChangesAsync(cancellationToken);
    //        return Result.Success(true);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error updating exam");
    //        return Result.Failure<bool>(ExamErrors.ExamUpdateError);
    //    }
    //}
    //// delete Exam
    //public async Task<Result<bool>> DeleteExamAsync(int id, CancellationToken cancellationToken = default)
    //{
    //    var exam = await _dbContext.Exams
    //        .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    //    if (exam == null)
    //    {
    //        return Result.Failure<bool>(ExamErrors.ExamNotFoundError);
    //    }
    //    try
    //    {
    //        // Delete file if exists
    //        if (!string.IsNullOrEmpty(exam.Content))
    //        {
    //            var filePath = Path.Combine(_filesPath, exam.Content);
    //            if (File.Exists(filePath))
    //            {
    //                File.Delete(filePath);
    //            }
    //        }
    //        _dbContext.Exams.Remove(exam);
    //        await _dbContext.SaveChangesAsync(cancellationToken);
    //        return Result.Success(true);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error deleting exam");
    //        return Result.Failure<bool>(ExamErrors.ExamDeleteError);
    //    }
    //}

    //add Teacher to StudyLevel  ==============================
    public async Task<Result<bool>> AddTeacherToStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default)
    {
        var Teacher = await _dbContext.Teachers
            .AnyAsync(t => t.Id == teacherId, cancellationToken);
        if (!Teacher)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        var studyLevel = await _dbContext.StudyLevels
            .AnyAsync(sl => sl.Id == studyLevelId, cancellationToken);
        if (!studyLevel)
        {
            return Result.Failure<bool>(StudyLevelErrors.StudyLevelNotFoundError);
        }

        var teacherStudyLevel = new TeacherStudyLevel
        {
            TeacherId = teacherId,
            StudyLevelId = studyLevelId
        };
        await _dbContext.TeacherStudyLevels.AddAsync(teacherStudyLevel, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    //add Teacher to  Course
    public async Task<Result<bool>> AddTeacherToCourseAsync(int TeacherId, int courseId, CancellationToken cancellationToken = default)
    {
        var teacher = await _dbContext.Teachers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == TeacherId, cancellationToken);
        if (teacher == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }

        if (teacher.IsDeleted == true)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherWasDeletedFoundError);
        }

        // Check if the teacher is already assigned to the course
        var teacherCourses = await _dbContext.TeacherCourses
            .FirstOrDefaultAsync(t => t.TeacherId == TeacherId && t.CourseId == courseId, cancellationToken);
        if (teacherCourses != null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherAlreadyAssignedToCourseError);
        }
        var course = await _dbContext.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        var StudyLevelId = course!.StudyLevelId;

        var TeacherLevels = await _dbContext.TeacherStudyLevels
            .FirstOrDefaultAsync(tsl => tsl.TeacherId == TeacherId
                               && tsl.StudyLevelId == StudyLevelId, cancellationToken);
        if (TeacherLevels == null)
        {
            var TeacherLevel = new TeacherStudyLevel
            {
                TeacherId = TeacherId,
                StudyLevelId = StudyLevelId
            };
            await _dbContext.TeacherStudyLevels.AddAsync(TeacherLevel, cancellationToken);
        }

        var teacherCourse = new TeacherCourse
        {
            TeacherId = TeacherId,
            CourseId = courseId
        };

        try
        {

            await _dbContext.TeacherCourses.AddAsync(teacherCourse, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch
        {
            return Result.Failure<bool>(TeacherErrors.TeacherAssignToCourseError);
        }

    }
    // delete Teacher from  Course
    public async Task<Result<bool>> DeleteTeacherFromCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default)
    {
        var teacherCourse = await _dbContext.TeacherCourses
            .Include(tc => tc.Teacher)
            .Include(t => t.Course)

            .FirstOrDefaultAsync(tc => tc.TeacherId == teacherId && tc.CourseId == courseId, cancellationToken);
        if (teacherCourse == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }

        // Check if the teacher teaches other courses at the same study level

        var teacherCourseLevel = await _dbContext.TeacherCourses
           .Include(t => t.Course)
           .FirstOrDefaultAsync(tc => tc.TeacherId == teacherId && tc.CourseId != courseId &&
                                   tc.Course.StudyLevelId == teacherCourse.Course.StudyLevelId, cancellationToken);

        if (teacherCourseLevel == null)
        {
            // If not, remove the teacher's association with the study level
            var teacherStudyLevel = await _dbContext.TeacherStudyLevels
                .FirstOrDefaultAsync(tsl => tsl.TeacherId == teacherId && tsl.StudyLevelId == teacherCourse.Course.StudyLevelId, cancellationToken);
            if (teacherStudyLevel != null)
            {
                _dbContext.TeacherStudyLevels.Remove(teacherStudyLevel);
            }

        }

        try
        {
            _dbContext.TeacherCourses.Remove(teacherCourse);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting teacher from course");
            return Result.Failure<bool>(TeacherErrors.TeacherDeleteFromCourseError);
        }
    }

    // add ScheduleTeacherCourse
    public async Task<Result<bool>> AddLecToScheduleAsync(AddScheduleLec request, CancellationToken cancellationToken = default)
    {


        // Check if the schedule time is valid
        if (request.StartTime >= request.EndTime)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleTimeError);
        }
        // Check for overlapping schedules
        var overlappingSchedules = await _dbContext.ScheduleTeacherCourses
            .FirstOrDefaultAsync(stc => stc.ScheduleDayesId == request.ScheduleDayesId &&
                             stc.StartTime < request.EndTime &&
                             stc.EndTime > request.StartTime, cancellationToken);
        if (overlappingSchedules != null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleTimeError);
        }

        // Get Day name 
        var dayname = await _dbContext.scheduleDayes
                      .AsNoTracking()
                      .FirstOrDefaultAsync(i => i.Id == request.ScheduleDayesId, cancellationToken);
        if (dayname == null)
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayNotFoundError);
        // Check if the teacher is Available for the schedule at this time
        var Teacher = await _dbContext.Teachers.
            Include(i => i.ScheduleTeacherCourses)
               .ThenInclude(s => s.scheduleDayes)
                 .ThenInclude(i => i.AcademicSchedule)
                   .ThenInclude(i => i.AcademicYear)
             .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TeacherId, cancellationToken);
        if (Teacher == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        var teacherAvailable = Teacher!.ScheduleTeacherCourses.Where(t => t.StartTime < request.EndTime
                             && t.EndTime > request.StartTime && t.scheduleDayes.AcademicSchedule.AcademicYear.IsCurrent == true
                              && (dayname != null ? t.scheduleDayes.DayName == dayname.DayName : false)).ToList();
        // If the teacher is not available, return an error
        if (teacherAvailable.Any())
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotAvailableError);
        }


        var scheduleTeacherCourse = request.Adapt<ScheduleTeacherCourse>();
        scheduleTeacherCourse.Duration = request.EndTime - request.StartTime; // Calculate duration
        await _dbContext.ScheduleTeacherCourses.AddAsync(scheduleTeacherCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // update Lec to schedule
    public async Task<Result<bool>> UpdateLecToScheduleAsync(UpdateScheduleLec request, CancellationToken cancellationToken = default)
    {
        var scheduleTeacherCourse = await _dbContext.ScheduleTeacherCourses
            .FirstOrDefaultAsync(stc => stc.Id == request.Id, cancellationToken);
        if (scheduleTeacherCourse == null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleNotFoundError);
        }

        // Check if the schedule time is valid
        if (request.StartTime >= request.EndTime)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleTimeError);
        }

        // Check for overlapping schedules
        var overlappingSchedules = await _dbContext.ScheduleTeacherCourses
            .FirstOrDefaultAsync(stc => stc.ScheduleDayesId == request.ScheduleDayesId &&
                             stc.StartTime < request.EndTime &&
                             stc.EndTime > request.StartTime && stc.Id != request.Id, cancellationToken);
        if (overlappingSchedules != null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleTimeError);
        }

        // Get Day name 
        var dayname = await _dbContext.scheduleDayes
                      .AsNoTracking()
                      .FirstOrDefaultAsync(i => i.Id == request.ScheduleDayesId, cancellationToken);
        if (dayname == null)
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayNotFoundError);
        // Check if the teacher is Available for the schedule at this time
        var Teacher = await _dbContext.Teachers.
             Include(i => i.ScheduleTeacherCourses)
                .ThenInclude(s => s.scheduleDayes)
                  .ThenInclude(i => i.AcademicSchedule)
                    .ThenInclude(i => i.AcademicYear)
         .AsNoTracking()
         .FirstOrDefaultAsync(t => t.Id == request.TeacherId, cancellationToken);
        if (Teacher == null)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        var teacherAvailable = Teacher!.ScheduleTeacherCourses.Where(t => t.StartTime < request.EndTime
                      && t.EndTime > request.StartTime && t.scheduleDayes.AcademicSchedule.AcademicYear.IsCurrent == true
                       && (dayname != null ? t.scheduleDayes.DayName == dayname.DayName : false)
                       && t.Id != request.Id
                       ).ToList();
        // If the teacher is not available, return an error
        if (teacherAvailable.Any())
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotAvailableError);
        }
        // Update properties
        scheduleTeacherCourse = request.Adapt(scheduleTeacherCourse);
        scheduleTeacherCourse.Duration = request.EndTime - request.StartTime; // Calculate duration
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating schedule lecture");
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleUpdateError);
        }
    }
    // delete Lec to schedule
    public async Task<Result<bool>> DeleteLecToScheduleAsync(int id, CancellationToken cancellationToken = default)
    {
        var scheduleTeacherCourse = await _dbContext.ScheduleTeacherCourses
            .FirstOrDefaultAsync(stc => stc.Id == id, cancellationToken);
        if (scheduleTeacherCourse == null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleNotFoundError);
        }
        try
        {
            _dbContext.ScheduleTeacherCourses.Remove(scheduleTeacherCourse);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting schedule lecture");
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDeleteError);
        }
    }

    // Add Schedule
    public async Task<Result<bool>> CreateScheduleAsync(CreateSchedule request, CancellationToken cancellationToken = default)
    {

        // Check if the schedule is elready exists for the given StudyLevelId, AcademicYearId, and SemesterId 
        var ScheduleDate = await _dbContext.AcademicSchedules
            .SingleOrDefaultAsync(s => s.StudyLevelId == request.StudyLevelId
            && s.AcademicYearId == request.AcademicYearId && s.SemesterId == request.SemesterId
            && s.ScheduleTimeId == request.ScheduleTimeId, cancellationToken);
        if (ScheduleDate != null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleAlreadyExistsError);
        }

        var schedule = request.Adapt<AcademicSchedule>();

        await _dbContext.AcademicSchedules.AddAsync(schedule, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Update Schedule
    public async Task<Result<bool>> UpdateScheduleAsync(UpdateSchedule request, CancellationToken cancellationToken = default)
    {
        var schedule = await _dbContext.AcademicSchedules
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);
        if (schedule == null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleNotFoundError);
        }
        // Update properties
        schedule = request.Adapt(schedule);
        // Ensure the schedule is not already exists for the given StudyLevelId, AcademicYearId, and SemesterId
        var existingSchedule = await _dbContext.AcademicSchedules
            .SingleOrDefaultAsync(s => s.Id != request.Id && s.StudyLevelId == request.StudyLevelId
            && s.AcademicYearId == request.AcademicYearId
            && s.SemesterId == request.SemesterId && s.ScheduleTimeId == request.ScheduleTimeId, cancellationToken);
        if (existingSchedule != null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleAlreadyExistsError);
        }
        // Update schedule properties

        schedule.Name = request.Name;
        schedule.AcademicYearId = request.AcademicYearId;
        schedule.SemesterId = request.SemesterId;
        schedule.StudyLevelId = request.StudyLevelId;

        _logger.LogInformation($"Schedule with ID {request.Id} updated successfully.");
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating schedule");
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleUpdateError);
        }
    }

    // Delete Schedule
    public async Task<Result<bool>> DeleteScheduleAsync(int id, CancellationToken cancellationToken = default)
    {
        var schedule = await _dbContext.AcademicSchedules
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (schedule == null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleNotFoundError);
        }
        try
        {
            _dbContext.AcademicSchedules.Remove(schedule);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting schedule");
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDeleteError);
        }
    }

    // Add schedule Day
    public async Task<Result<bool>> CreateScheduleDayAsync(CreateScheduleDay request, CancellationToken cancellationToken = default)
    {

        // Check if the day already exists for the given schedule
        var existingDay = await _dbContext.scheduleDayes
            .FirstOrDefaultAsync(sd => sd.AcademicScheduleId == request.AcademicScheduleId && sd.DayName == request.DayName, cancellationToken);
        if (existingDay != null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayAlreadyExistsError);
        }
        var scheduleDay = request.Adapt<ScheduleDayes>();
        await _dbContext.scheduleDayes.AddAsync(scheduleDay, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Update schedule Day
    public async Task<Result<bool>> UpdateScheduleDayAsync(UpdateScheduleDay request, CancellationToken cancellationToken = default)
    {
        var scheduleDay = await _dbContext.scheduleDayes
            .FirstOrDefaultAsync(sd => sd.Id == request.Id, cancellationToken);
        if (scheduleDay == null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayNotFoundError);
        }
        // Check if the day already exists for the given schedule
        var existingDay = await _dbContext.scheduleDayes
            .FirstOrDefaultAsync(sd => sd.Id != request.Id && sd.AcademicScheduleId == scheduleDay.AcademicScheduleId
            && sd.DayName == request.DayName, cancellationToken);
        if (existingDay != null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayAlreadyExistsError);
        }
        // Update properties
        scheduleDay = request.Adapt(scheduleDay);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating schedule day");
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayUpdateError);
        }
    }
    // Delete schedule Day
    public async Task<Result<bool>> DeleteScheduleDayAsync(int id, CancellationToken cancellationToken = default)
    {
        var scheduleDay = await _dbContext.scheduleDayes
            .FirstOrDefaultAsync(sd => sd.Id == id, cancellationToken);
        if (scheduleDay == null)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayNotFoundError);
        }
        try
        {
            _dbContext.scheduleDayes.Remove(scheduleDay);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting schedule day");
            return Result.Failure<bool>(AcademicScheduleErrors.AcademicScheduleDayDeleteError);
        }
    }




    // Add JobDiscount
    public async Task<Result<bool>> CreateJobDiscountAsync(CreateJobDiscount request, CancellationToken cancellationToken = default)
    {
        var jobDiscount = request.Adapt<Job_Discount>();
        await _dbContext.job_Discounts.AddAsync(jobDiscount, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // Update JobDiscount
    public async Task<Result<bool>> UpdateJobDiscountAsync(UpdateJobDiscount request, CancellationToken cancellationToken = default)
    {
        var jobDiscount = await _dbContext.job_Discounts
            .SingleOrDefaultAsync(jd => jd.Id == request.Id, cancellationToken);
        if (jobDiscount == null)
        {
            return Result.Failure<bool>(JobDiscountErrors.JobDiscountNotFoundError);
        }
        // Update properties
        jobDiscount.Discount = request.Discount;
        jobDiscount.Mex_Students = request.Mex_Students;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating job discount");
            return Result.Failure<bool>(JobDiscountErrors.JobDiscountUpdateError);
        }
    }
    // Delete JobDiscount
    public async Task<Result<bool>> DeleteJobDiscountAsync(int id, CancellationToken cancellationToken = default)
    {
        var jobDiscount = await _dbContext.job_Discounts
            .SingleOrDefaultAsync(jd => jd.Id == id, cancellationToken);
        if (jobDiscount == null)
        {
            return Result.Failure<bool>(JobDiscountErrors.JobDiscountNotFoundError);
        }
        try
        {
            _dbContext.job_Discounts.Remove(jobDiscount);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting job discount");
            return Result.Failure<bool>(JobDiscountErrors.JobDiscountDeleteError);
        }
    }

    // Add DiscountCode
    public async Task<Result<bool>> CreateDiscountCodeAsync(CreateDiscountCode request, CancellationToken cancellationToken = default)
    {
        var existingCode = await _dbContext.discount_Codes
            .AnyAsync(dc => dc.Code == request.Code, cancellationToken);
        if (existingCode)
        {
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeAlreadyExistsError);
        }
        var teacherExists = await _dbContext.Teachers
            .AnyAsync(t => t.Id == request.TeacherId, cancellationToken);
        if (!teacherExists)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        var discountCode = request.Adapt<Discount_Code>();
        discountCode.IsActive = true; // Set default value for IsActive
        await _dbContext.discount_Codes.AddAsync(discountCode, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // Update DiscountCode
    public async Task<Result<bool>> UpdateDiscountCodeAsync(UpdateDiscountCode request, CancellationToken cancellationToken = default)
    {
        var discountCode = await _dbContext.discount_Codes
            .SingleOrDefaultAsync(dc => dc.Id == request.Id, cancellationToken);
        if (discountCode == null)
        {
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeNotFoundError);
        }
        // Update properties
        var teacherid = discountCode.TeacherId;
        discountCode = request.Adapt(discountCode);
        discountCode.TeacherId = teacherid; // Keep the original TeacherId
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating discount code");
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeUpdateError);
        }
    }
    // Active or Deactivate DiscountCode
    public async Task<Result<bool>> ToggleDiscountCodeStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var discountCode = await _dbContext.discount_Codes
            .SingleOrDefaultAsync(dc => dc.Id == id, cancellationToken);
        if (discountCode == null)
        {
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeNotFoundError);
        }
        // Toggle IsActive status
        discountCode.IsActive = !discountCode.IsActive;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling discount code status");
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeUpdateError);
        }
    }
    // Delete DiscountCode
    public async Task<Result<bool>> DeleteDiscountCodeAsync(int id, CancellationToken cancellationToken = default)
    {
        var discountCode = await _dbContext.discount_Codes
            .FirstOrDefaultAsync(dc => dc.Id == id, cancellationToken);
        if (discountCode == null)
        {
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeNotFoundError);
        }
        try
        {
            _dbContext.discount_Codes.Remove(discountCode);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting discount code");
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeDeleteError);
        }
    }

    // Add Student to School_Class
    public async Task<Result<bool>> AddStudentToSchoolClassAsync(int studentId, int schoolClassId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        if (student.PlanId == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInOnlinePlan);
        }
        if ((student.PlanId != 2 && student.PlanId != 3) || student.IsPayed == false)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInOnlinePlan);
        }

        //if (student.IsPayed == false)
        //{
        //    return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInOnlinePlan);
        //}

        // Check if the school class exists
        var schoolClassExists = await _dbContext.school_Classes
            .AnyAsync(sc => sc.Id == schoolClassId, cancellationToken);
        if (!schoolClassExists)
        {
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        student.School_ClassId = schoolClassId;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding student to school class");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }

    // Remove Student from School_Class
    public async Task<Result<bool>> RemoveStudentFromSchoolClassAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        student.School_ClassId = null; // Remove association
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing student from school class");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }
    // display all students applications
    public async Task<Result<PaginatedList<StudentApplication>>> GetAllStudentsApplicationsAsync(RequestFilters requestFilters, CancellationToken cancellationToken = default)
    {

        var studentsQuery = _dbContext.Students
        .Include(i => i.Stage)
        .Include(s => s.User)
        .Include(s => s.StudyLevel)
        .Where(s => !s.User.EmailConfirmed);
        var applicationsQuery = studentsQuery.Select(s => new StudentApplication
        {
            Id = s.Id,
            ParentId = s.ParentId,
            Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
            Photo = string.IsNullOrEmpty(s.User.Photo) ? null
                : $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}/images/{s.User.Photo}",
            Stage = s.Stage!.Name,
            Study_Level = s.StudyLevel!.Level,
        });
        var result = await PaginatedList<StudentApplication>.CreateAsync(applicationsQuery, requestFilters.PageNumber, requestFilters.PageSize, cancellationToken);
        return Result.Success(result);
        //var students =  _dbContext.Students
        //    .Include(i => i.Stage)
        //    .Include(s => s.User)
        //    .Include(s => s.StudyLevel)
        //    .Where(s => !s.User.EmailConfirmed);

        //var applications = students
        //    .Select(s => new StudentApplication
        //    {
        //        Id = s.Id,
        //        Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
        //        Photo = string.IsNullOrEmpty(s.User.Photo) ? null
        //            : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/GetStaticFiles/images/{s.User.Photo}",
        //        Stage = s.Stage!.Name,
        //        Study_Level = s.StudyLevel!.Level,
        //    });



        //var result = await PaginatedList<StudentApplication>.CreateAsync(applications, requestFilters.PageNumber, requestFilters.PageSize);

        //return Result.Success(result);

    }
    // delete Student Application
    public async Task<Result<bool>> RejectionStudentApplicationAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include(s => s.User)
            .Include(i => i.Parent)
            .ThenInclude(i => i.User)
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        try
        {


            // sent reject email to student
            var Email = student.Parent!.User.Email;
            var name = $"{student.User!.FirstName} {student.User.SecondName} {(student.User.ThirdName != null ? student.User.ThirdName : string.Empty)}".Trim();
            // var emailContent = $"Dear{student.User.SecondName}, \r\n\r\nThank you for submitting {student.User.FirstName} {student.User.SecondName}'s application to Edu-Smart. After careful review, we regret to inform you that we cannot approve the application at this time.";
            //var Subject = $" Application Decision {name}";


            var emailContent = $@"
                Dear {name},

                Thank you for submitting {student.User.FirstName} {student.User.SecondName}'s application to Edu-Smart. 
                After careful review, we regret to inform you that we cannot approve the application at this time.

                We encourage you to apply again in the future and wish you and your child all the best.

                Best regards,
                Edu-Smart Team

                ---------------------------------------------------------

                عزيزي ولي الأمر،

                نشكر لكم تقديم طلب تسجيل الطالب {student.User.FirstName} {student.User.SecondName} في منصة Edu-Smart.  
                وبعد المراجعة الدقيقة، يؤسفنا إبلاغكم بعدم الموافقة على الطلب في الوقت الحالي.  

                نتمنى لكم ولطفلكم كل التوفيق، ونرحب بكم للتقديم مرة أخرى مستقبلًا.  

                مع خالص التحية،  
                فريق Edu-Smart
                ";

            var Subject = $"Application Decision – {name}";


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
            // Delete user account
            if (student.User != null)
            {
                _dbContext.Users.Remove(student.User);
            }
            // Delete student record
            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync(cancellationToken);


            // Send rejection email using Hangfire
            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(Email, Subject, emailContent));

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, "Error deleting student application");
            return Result.Failure<bool>(UserErrors.UserDeleteError);
        }
    }
    // accept Student Application
    public async Task<Result<bool>> AcceptStudentApplicationAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include(s => s.User)
            .Include(i => i.Parent)
            .ThenInclude(i => i.User)
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        if (student.User.EmailConfirmed)
        {
            return Result.Failure<bool>(UserErrors.UserAlreadyConfirmedError);
        }
        // Confirm user email
        student.User.EmailConfirmed = true;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);


            // send email to student or parent
            var Email = student.Parent!.User.Email;
            var name = $"{student.User!.FirstName} {student.User.SecondName} {(student.User.ThirdName != null ? student.User.ThirdName : string.Empty)}".Trim();
            //var emailContent = $"Welcome {student.User.SecondName}, \r\n\r\nWe are pleased to inform you that {student.User.FirstName} {student.User.SecondName}'s application to Edu-Smart has been approved.";
            // var Subject = $" Application Approved {name} -  at Edu-Smart";
            var emailContent = $@"
                Welcome {name},

                We are pleased to inform you that {student.User.FirstName} {student.User.SecondName}'s application to Edu-Smart has been approved. 
                Your child is now officially part of our safe and engaging learning community.

                We look forward to supporting your child's educational journey.

                Best regards,
                Edu-Smart Team

                ---------------------------------------------------------

                مرحبًا {name}،

                يسعدنا إبلاغكم بأنه قد تم قبول طلب تسجيل الطالب {student.User.FirstName} {student.User.SecondName} في منصة Edu-Smart.  
                وبهذا أصبح طفلكم جزءًا من مجتمعنا التعليمي الآمن والممتع.  

                نتطلع إلى دعم رحلة طفلكم التعليمية بكل اهتمام.  

                مع خالص التحية،  
                فريق Edu-Smart
                ";

            var Subject = $"Application Approved – {name} at Edu-Smart";

            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(Email, Subject, emailContent));
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting student application");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }


    // get all study levels and their school classes   
    public async Task<Result<StudyLevelWithSchoolClasses>> GetAllStudyLevelsWithSchoolClassesAsync(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var studyLevels = await _dbContext.StudyLevels
            .Include(sl => sl.School_Classes)
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.Id == studyLevelId, cancellationToken);

        if (studyLevels == null)
        {
            return Result.Failure<StudyLevelWithSchoolClasses>(StudyLevelErrors.NoStudyLevelsFoundError);
        }

        var result = new StudyLevelWithSchoolClasses
        {
            Id = studyLevels.Id,
            Name = studyLevels.Level,
            SchoolClasses = studyLevels.School_Classes.Select(sc => new Display_School_Class
            {
                Id = sc.Id,
                Name = sc.Name,
                Capacity = sc.Capacity
            }).ToList()
        };
        return Result.Success(result);
    }
    // school class detiles
    // Get complete school class details including teachers, students and schedule
    public async Task<Result<SchoolClassDetails>> GetSchoolClassDetailsAsync(int schoolClassId, CancellationToken cancellationToken = default)
    {
        // Get school class with all related data
        var schoolClass = await _dbContext.school_Classes

            .Include(sc => sc.StudyLevel)
                .ThenInclude(sc => sc.Stage)
            .Include(sc => sc.Students)
                .ThenInclude(s => s.User)
            .Include(sc => sc.Students)
                .ThenInclude(s => s.Plan)
            .Include(sc => sc.Students)
                .ThenInclude(s => s.Parent)
                  .ThenInclude(p => p.Phones)
            .AsNoTracking()
            .FirstOrDefaultAsync(sc => sc.Id == schoolClassId, cancellationToken);

        if (schoolClass == null)
            return Result.Failure<SchoolClassDetails>(SchoolClassErrors.SchoolClassNotFoundError);

        // Build the response
        var result = new SchoolClassDetails
        {
            Id = schoolClass.Id,
            Name = schoolClass.Name,
            Stage = schoolClass.StudyLevel!.Stage?.Name ?? null!,
            Capacity = schoolClass.Capacity ?? null,

            classStudents = schoolClass.Students
                .Where(s => s.School_ClassId == schoolClassId && s.User.EmailConfirmed)
                .Select(s => new classStudents
                {
                    Id = s.Id,
                    Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName ?? string.Empty)}".Trim(),
                    ParentPhones = s.Parent.Phones.Select(i => i.Phone).ToList(),
                    Plan = s.Plan!.Name ?? null!,
                }).ToList(),

        };
        result.courentStudents = result.classStudents.Count; // Current number of students

        //// Map courses
        //if (schoolClass.teaherAndSchoolClasses.Any())
        //{
        //    result.semesterCourses = schoolClass.teaherAndSchoolClasses
        //         .GroupBy(tsc => tsc.Course.SemesterId)
        //         .OrderBy(g => g.Key)
        //         .Select(g => new SemesterCourses
        //         {
        //             SemesterId = g.Key,
        //             SemesterName = g.First().Course.Semester.Name,
        //             Courses = g.Select(tsc => new classtCourses
        //             {
        //                 CourseId = tsc.CourseId,
        //                 CourseNameName = tsc.Course.Name,
        //                 TeacherName = $"{tsc.Teacher.User.FirstName} {tsc.Teacher.User.SecondName} {(tsc.Teacher.User.ThirdName ?? string.Empty)}".Trim(),
        //                 TeacherId = tsc.TeacherId
        //             }).ToList()
        //         })
        //         .ToList();
        //}


        return Result.Success(result);
    }

    // Get class schedule 

    public async Task<Result<classSchedule>> GetClassScheduleAsync(int studyLevelId, int semesterId, int ScheduleTimeId, int? YearId = null, CancellationToken cancellationToken = default)
    {

        int YearIdValue;
        if (YearId.HasValue)
        {
            YearIdValue = YearId.Value;
        }
        else
        {
            YearIdValue = await _dbContext.AcademicYears
                .AsNoTracking()
                .Where(ay => ay.IsCurrent)
                .Select(ay => ay.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }


        var schedule = await _dbContext.AcademicSchedules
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
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudyLevelId == studyLevelId && s.SemesterId == semesterId
                        && s.AcademicYearId == YearIdValue && s.ScheduleTimeId == ScheduleTimeId, cancellationToken);
        //.FirstOrDefaultAsync(cancellationToken);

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
                //.OrderBy(sd => sd.DayName)
                .Select(sd => new ScheduleDayesDto
                {
                    Id = sd.Id,
                    DayName = sd.DayName,
                    Lectures = sd.ScheduleTeacherCourses
                        .OrderBy(stc => stc.StartTime)
                        .Select(stc => new ScheduleDetails
                        {
                            Id = stc.Id,
                            TeacherName = $"{stc.Teacher.User.FirstName} {stc.Teacher.User.SecondName}",
                            TeacherId = stc.TeacherId,
                            CourseName = stc.Course.Name,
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


    // Add Student By Exal Sheet
    public async Task<Result<ImportResult>> ImportStudentsFromExcel(IFormFile file, CancellationToken cancellationToken = default)
    {
        var result = new ImportResult();
        var students = new List<Student>();
        var errors = new List<string>();

        using (var stream = new MemoryStream())
        {
            await file.CopyToAsync(stream);

            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // تخطي الصف الأول (العناوين)
                {
                    try
                    {
                        // التحقق من تاريخ الميلاد أولاً
                        var dateString = worksheet.Cells[row, 2].Text.Trim();
                        if (!DateTime.TryParse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDateTime))
                        {
                            errors.Add($"Row {row}: Invalid date format. Please use MM/dd/yyyy format");
                            continue;
                        }
                        if (birthDateTime > DateTime.Now)
                        {
                            errors.Add($"Row {row}: Birth date cannot be in the future");
                            continue;
                        }
                        var studentDto = new CreateStudentFromExcel
                        {
                            // add first and scecend name and country and governorate
                            FirstName = worksheet.Cells[row, 1].Text.Trim(),
                            SecondName = worksheet.Cells[row, 2].Text.Trim(), // Assuming the second name is in the same cell as the first name
                            ThirdName = worksheet.Cells[row, 3].Text.Trim(),
                            Country = worksheet.Cells[row, 4].Text.Trim(),
                            Governorate = worksheet.Cells[row, 5].Text.Trim(),
                            BirthDate = DateOnly.FromDateTime(DateTime.Parse(worksheet.Cells[row, 6].Text)),
                            Gender = worksheet.Cells[row, 7].Text.Trim(),
                            Phone_Number = worksheet.Cells[row, 8].Text.Trim(),
                            SSN = worksheet.Cells[row, 9].Text.Trim(),
                            Email = worksheet.Cells[row, 10].Text.Trim(),
                            Password = worksheet.Cells[row, 11].Text.Trim(),
                            StageId = int.Parse(worksheet.Cells[row, 12].Text.Trim()),
                            StudyLevelId = int.Parse(worksheet.Cells[row, 13].Text.Trim()),
                            SemesterId = int.Parse(worksheet.Cells[row, 14].Text.Trim())
                        };

                        var validationResult = await validato.ValidateAsync(studentDto);
                        if (!validationResult.IsValid)
                        {
                            errors.Add($"Row {row}: {string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}");
                            continue;
                        }

                        // التحقق من التكرارات
                        if (await _dbContext.Users.AnyAsync(s => s.SSN == studentDto.SSN))
                        {
                            errors.Add($"Row {row}: SSN {studentDto.SSN} already exists");
                            continue;
                        }

                        if (await _dbContext.Users.AnyAsync(s => s.Email == studentDto.Email))
                        {
                            errors.Add($"Row {row}: Email {studentDto.Email} already exists");
                            continue;
                        }
                        if (await _dbContext.Stages.AnyAsync(s => s.Id == studentDto.StageId))
                        {
                            errors.Add($"Row {row}: Stage {studentDto.StageId} Not exists");
                            continue;
                        }
                        if (await _dbContext.StudyLevels.AnyAsync(s => s.Id == studentDto.StudyLevelId))
                        {
                            errors.Add($"Row {row}: Study Level {studentDto.StudyLevelId} Not exists");
                            continue;
                        }
                        if (await _dbContext.Semesters.AnyAsync(s => s.Id == studentDto.SemesterId))
                        {
                            errors.Add($"Row {row}: Semester {studentDto.SemesterId} Not exists");
                            continue;
                        }

                        var user = studentDto.Adapt<User>();
                        user.UserName = studentDto.Email;
                        user.EmailConfirmed = true;
                        var save = await _userManager.CreateAsync(user, user.Password);
                        if (save.Succeeded)
                        {
                            // Add Roles to user
                            await _userManager.AddToRoleAsync(user, DefaultRoles.Student);

                            var student = studentDto.Adapt<Student>();
                            student.UserId = user.Id;


                            students.Add(student);
                            result.SuccessCount++;

                        }
                        else
                        {
                            errors.Add($"Row {row}: User creation failed - {string.Join(", ", save.Errors.Select(e => e.Description))}");
                            continue;


                        }

                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Row {row}: Error processing data - {ex.Message}");
                    }
                }
            }
        }

        if (students.Any())
        {
            await _dbContext.Students.AddRangeAsync(students, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        result.Errors = errors;
        return Result.Success(result);
    }
    // Upload Files to students
    public async Task<Result<FileUploadResult>> UploadStudentFiles(List<IFormFile> files)
    {
        var result = new FileUploadResult();

        foreach (var file in files)
        {
            try
            {
                // استخراج الرقم القومي من اسم الملف
                var fileName = Path.GetFileNameWithoutExtension(file.FileName);
                var ssn = ExtractSSNFromFileName(fileName);

                if (string.IsNullOrEmpty(ssn))
                {
                    result.Errors.Add($"File '{file.FileName}' doesn't contain valid SSN");
                    continue;
                }

                // التحقق من وجود الطالب
                var user = await _dbContext.Users.Include(i => i.Student)
                    .FirstOrDefaultAsync(s => s.SSN == ssn);

                if (user == null)
                {
                    result.Errors.Add($"Student with SSN '{ssn}' not found (file: {file.FileName})");
                    continue;
                }

                // التحقق من صحة الملف
                var validationResult = await fileValidator.ValidateAsync(file);
                if (!validationResult.IsValid)
                {
                    result.Errors.AddRange(validationResult.Errors.Select(e => $"{file.FileName}: {e}"));
                    continue;
                }


                // تحديد نوع الملف ومساره
                bool isImage = IsImageFile(file.FileName);
                string uploadPath = isImage ? _imagesPath : _filesPath;
                string fileUrlPath = isImage ? "/images/" : "/files/";

                // إنشاء اسم فريد للملف
                //var uniqueFileName = $"{ssn}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                //var filePath = Path.Combine(uploadPath, uniqueFileName);

               
                // اسم الملف بدون الامتداد + استبدال المسافات
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName).Replace(" ", "_");
                // الامتداد
                string extension = Path.GetExtension(file.FileName).ToLower();
                // التاريخ + الساعة والدقيقة
                string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                // تركيب الاسم الجديد
                string FileName = $"{fileNameWithoutExt}_{today}{extension}";

                var filePath = Path.Combine(uploadPath, FileName);
               

                // حفظ الملف
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // تحديث بيانات الطالب
                if (isImage)
                {
                    user.Photo = FileName;
                }
                else
                {
                    user.Student!.Last_educational_qualification = file.FileName;
                }

                result.UploadedFiles.Add(new UploadedFileInfo
                {
                    OriginalName = FileName,
                    SavedPath = filePath,
                    SSN = ssn,
                    FileType = isImage ? "image" : "file"
                });

                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error processing file '{file.FileName}': {ex.Message}");
            }
        }

        if (result.SuccessCount > 0)
        {
            await _dbContext.SaveChangesAsync();
        }

        return Result.Success(result);
    }


    private string ExtractSSNFromFileName(string fileName)
    {
        // افترض أن الرقم القومي هو الجزء الرقمي من اسم الملف
        var match = Regex.Match(fileName, @"\d{14}");
        return match.Success ? match.Value : null;
    }

    private bool IsImageFile(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLower();
        return FileSettings.AllowedImagesExtensions.Contains(extension);
    }


    // display all parent request to job Discount 
    public async Task<Result<PaginatedList<ParentJobDiscountRequestDto>>> GetAllParentJobDiscountRequestsAsync(RequestFilters filters, CancellationToken cancellationToken = default)
    {
        var request = _httpContextAccessor.HttpContext?.Request;


        var query = _dbContext.Parents
            .Include(p => p.User)
            .Where(p => p.ProofEmployment != null && p.Job_DiscountIdApply != null && p.Job_DiscountNameApply != null)
            .Select(p => new ParentJobDiscountRequestDto
            {
                ParentId = p.Id,
                ParentName = $"{p.User.FirstName} {p.User.SecondName} {(p.User.ThirdName ?? string.Empty)}".Trim(),
                ProofFile = $"{request!.Scheme}://{request.Host}/files/{p.ProofEmployment}",
                JobDiscountId = p.Job_DiscountIdApply,
                JobDiscountName = p.Job_DiscountNameApply ?? null,
            });

        var result = await PaginatedList<ParentJobDiscountRequestDto>.CreateAsync(query, filters.PageNumber, filters.PageSize, cancellationToken);
        return Result.Success(result);
    }
    // Accept parent job discount request
    public async Task<Result<bool>> AcceptParentJobDiscountRequestAsync(int parentId, int jobId, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .Include(p => p.Job_Discount)
            .FirstOrDefaultAsync(p => p.Id == parentId, cancellationToken);

        if (parent == null)
            return Result.Failure<bool>(UserErrors.UserNotFoundError);

        var job = await _dbContext.job_Discounts.SingleOrDefaultAsync(i => i.Id == jobId, cancellationToken);
        if (job == null)
            return Result.Failure<bool>(JobError.JobNotFoundError);



        try
        {
            // delete it from job discount request table
            parent.Job_DiscountIdApply = null;
            parent.Job_DiscountNameApply = null;
            // delete the proof file if it exists
            //if (!string.IsNullOrEmpty(parent.ProofEmployment))
            //{
            //    var proofPath = Path.Combine(_filesPath, parent.ProofEmployment);
            //    if (File.Exists(proofPath))
            //    {
            //        File.Delete(proofPath);
            //    }
            //}
            //parent.ProofEmployment = null; // Clear the proof file

            // Mark as accepted (add a property like IsJobDiscountAccepted if not present)
            parent.IsJobDiscountAccepted = true;
            parent.Job_DiscountId = jobId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            // Send notification email
            var email = parent.User.Email;
            var subject = "Job Discount Request Approved";
            var content = $"Dear {parent.User.FirstName},\n\nYour job discount request has been approved in{parent.Job_Discount!.Job} job.";
            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(email, subject, content));

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting parent job discount request");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }

    // Reject parent job discount request
    public async Task<Result<bool>> RejectParentJobDiscountRequestAsync(int parentId, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == parentId, cancellationToken);

        if (parent == null)
            return Result.Failure<bool>(UserErrors.UserNotFoundError);



        try
        {
            // delete it from job discount request table
            parent.Job_DiscountIdApply = null;
            parent.Job_DiscountNameApply = null;
            // delete the proof file if it exists
            if (!string.IsNullOrEmpty(parent.ProofEmployment))
            {
                var proofPath = Path.Combine(_filesPath, parent.ProofEmployment);
                if (File.Exists(proofPath))
                {
                    File.Delete(proofPath);
                }
            }
            parent.ProofEmployment = null; // Clear the proof file
            // Mark as rejected (add a property like IsJobDiscountAccepted if not present)
            parent.IsJobDiscountAccepted = false;
            parent.Job_DiscountId = null;

            await _dbContext.SaveChangesAsync(cancellationToken);

            // Send notification email
            var email = parent.User.Email;
            var subject = "Job Discount Request Rejected";
            var content = $"Dear {parent.User.FirstName},\n\nYour job discount request has been rejected.";
            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(email, subject, content));

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting parent job discount request");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }

    // display all job discount 
    public async Task<Result<List<Job_DiscountDisplay>>> GetAllJobDiscountsAsync(CancellationToken cancellationToken = default)
    {
        var jobDiscounts = await _dbContext.job_Discounts
            .Include(jd => jd.Parents)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        if (jobDiscounts == null || !jobDiscounts.Any())
        {
            return Result.Failure<List<Job_DiscountDisplay>>(JobDiscountErrors.JobDiscountNotFoundError);
        }
        var result = jobDiscounts.Select(jd => new Job_DiscountDisplay
        {
            Id = jd.Id,
            Job = jd.Job,
            Discount = jd.Discount,
            Mex_Students = jd.Mex_Students,
            Students_Count = jd.Parents.Count(p => p.IsJobDiscountAccepted && p.Job_DiscountId == jd.Id)
        }).ToList();
        return Result.Success(result);

    }
    // Display all discount codes
    public async Task<Result<List<DiscountCodeDisplay>>> GetAllDiscountCodesAsync(CancellationToken cancellationToken = default)
    {
        var discountCodes = await _dbContext.discount_Codes
            .Include(dc => dc.Teacher)
                .ThenInclude(t => t.User)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        if (discountCodes == null || !discountCodes.Any())
        {
            return Result.Failure<List<DiscountCodeDisplay>>(DiscountCodeErrors.DiscountCodeNotFoundError);
        }
        var result = discountCodes.Select(dc => new DiscountCodeDisplay
        {
            Id = dc.Id,
            Code = dc.Code,
            Discount = dc.Discount,
            IsActive = dc.IsActive,
            TeacherName = $"{dc.Teacher.User.FirstName} {dc.Teacher.User.SecondName} {(dc.Teacher.User.ThirdName ?? string.Empty)}".Trim(),
            ExpirationDate = dc.ExpirationDate,
            Profit_Percentage = dc.Profit_Percentage,
            Max_Uses = dc.Max_Uses,
            Current_Uses = dc.Current_Uses
        }).ToList();
        return Result.Success(result);
    }
    // Active or Deactivate DiscountCode
    public async Task<Result<bool>> UpdateDiscountCodeStatus(int DiscountCodeId, CancellationToken cancellationToken = default)
    {
        var discountCode = await _dbContext.discount_Codes
            .SingleOrDefaultAsync(dc => dc.Id == DiscountCodeId, cancellationToken);
        if (discountCode == null)
        {
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeNotFoundError);
        }
        // Activate or Deactivate DiscountCode
        discountCode.IsActive = !discountCode.IsActive;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating discount code status");
            return Result.Failure<bool>(DiscountCodeErrors.DiscountCodeUpdateError);
        }
    }
    // display student in each study level in onlin plan
    public async Task<Result<List<StudyLevelStudentsDto>>> GetStudentsByStudyLevelsInOnlinPlanAsync(CancellationToken cancellationToken = default)
    {
        var studyLevels = await _dbContext.plans_Levels
            .Include(i => i.StudyLevel)
               .ThenInclude(sl => sl.Students)
                 .ThenInclude(s => s.User)
            .Where(i => i.PlanId == 2)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        //if (studyLevels == null || !studyLevels.Any())
        //{
        //    return Result.Failure<List<StudyLevelStudentsDto>>(StudyLevelErrors.NoStudyLevelsFoundError);
        //}

        var result = studyLevels.Select(sl => new StudyLevelStudentsDto
        {
            Id = sl.StudylevelId,
            Level = sl.StudyLevel.Level,
            Students = sl.StudyLevel.Students
                .Where(s => s.User.EmailConfirmed && s.IsPayed == true && s.PlanId == 2 && s.School_ClassId == null) // Only include confirmed students
                .Select(s => new StudentInLevelDto
                {
                    Id = s.Id,
                    Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName ?? string.Empty)}".Trim(),
                    Photo = string.IsNullOrEmpty(s.User.Photo) ? null :
                        $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}/images/{s.User.Photo}",

                }).ToList()
        }).ToList();
        var stude = 5;
        return Result.Success(result);
    }
    // display student in each study level in onlin Courses
    public async Task<Result<List<StudyLevelStudentsToCoursesDto>>> GetStudentsByStudyLevelsInOnlinCoursesAsync(CancellationToken cancellationToken = default)
    {
        // Assuming you have a DbContext named 'context'
        var studentsInOnlineCourses = await _dbContext.Students
            .Include(s => s.StudyLevel)
            .Include(s => s.User)
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
            .Where(s => s.PlanId == 3 && s.School_ClassId == null && s.StudentCourses.Any()) // Filter by PlanId
            .ToListAsync(cancellationToken);

        // Grouping by StudyLevel and then by Course
        var result = studentsInOnlineCourses
            .GroupBy(s => s.StudyLevel)
            .Select(levelGroup => new StudyLevelStudentsToCoursesDto
            {
                // Id = levelGroup.Key.Id,
                Level = levelGroup.Key.Level,
                coursesAndStudents = levelGroup
                    .SelectMany(s => s.StudentCourses)
                    .GroupBy(sc => sc.Course)
                    .Select(courseGroup => new CoursesAndStudentsEnroole
                    {
                        CourseName = courseGroup.Key.Name,
                        CourseId = courseGroup.Key.Id,
                        Students = courseGroup.Select(s => new StudentInLevelDto
                        {
                            Id = s.Student.Id,
                            Name = $"{s.Student.User.FirstName} {s.Student.User.SecondName} {(s.Student.User.ThirdName ?? string.Empty)}".Trim(),
                            Photo = string.IsNullOrEmpty(s.Student.User.Photo) ? null :
                                        $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}/images/{s.Student.User.Photo}",
                        }).ToList()
                    }).ToList()
            }).ToList();

        return Result.Success(result);
    }

    // Add Student to School Class in onlin plan
    public async Task<Result<AddStudentToSchoolClassInOnlinPlanResponse>> AddStudentToSchoolClassInOnlinPlanAsync
        (AddStudentToSchoolClass request, CancellationToken cancellationToken = default)
    {


        if (request.studentDatas == null || !request.studentDatas.Any())
        {
            return Result.Failure<AddStudentToSchoolClassInOnlinPlanResponse>(StudentErrors.NoStudentsFoundInSchoolEnd);
        }
        var schoolClass = await _dbContext.school_Classes
            .Include(i => i.Students)
            .SingleOrDefaultAsync(sc => sc.Id == request.SchoolClassId, cancellationToken);
        if (schoolClass == null)
        {
            return Result.Failure<AddStudentToSchoolClassInOnlinPlanResponse>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        // check  class Capacity Before adding students
        if (schoolClass.Capacity > 0 && schoolClass.Capacity != null)
        {
            int currentStudentCount = schoolClass.Students?.Count() ?? 0;
            if ((schoolClass.Capacity - currentStudentCount) < request.studentDatas.Count())
            {
                return Result.Failure<AddStudentToSchoolClassInOnlinPlanResponse>(SchoolClassErrors.SchoolClassCapacityWasFullError);

            }
        }
        // Loop through each student ID and add them to the class
        var response = new AddStudentToSchoolClassInOnlinPlanResponse();
        foreach (var item in request.studentDatas)
        {
            var student = await _dbContext.Students
                .SingleOrDefaultAsync(s => s.Id == item.Id, cancellationToken);
            if (student == null)
            {
                response.countFailed++;
                response.Errors!.Add($"Student name {item.Name} not found.");
                continue;
            }
            // Check if the student is already in a class or if the class is full
            if (student.School_ClassId != null)
            {
                response.countFailed++;
                response.Errors!.Add($"Student name {item.Name} is already in a class.");
                continue;
            }
            if (student.PlanId != 2 && student.PlanId != 3)
            {
                response.countFailed++;
                response.Errors!.Add($"Student name {item.Name} is not enrolled in either onlin Plan or Plan onlin courses .");
                continue;
            }
            if (schoolClass.StudyLevelId != student.StudyLevelId)
            {
                response.countFailed++;
                response.Errors!.Add($"Student {item.Name} is in a different Study level than the Study level for this Class.");
                continue;
            }
            if (!student.IsPayed)
            {
                response.countFailed++;
                response.Errors!.Add($"Student {item.Name} is not payed this plan price .");
                continue;
            }
            if (student.PlanId == 3)
            {
                if (student.StudentCourses.Any(sc => sc.IsPayed != true))
                {
                    response.countFailed++;
                    response.Errors!.Add($"Student {item.Name} is not payed course price .");
                    continue;
                }
            }
            else
            {
                response.countSuccess++;
                student.School_ClassId = schoolClass.Id;
            }
        }
        try
        {

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding student to school class");
            return Result.Failure<AddStudentToSchoolClassInOnlinPlanResponse>(StudentErrors.StudentNotSavedError);
        }
    }

    // Add Student to Teacher in plan with PlanId = 3
    public async Task<Result<AddStudentToTeacherInPlanResponse>> AddStudentToTeacherInPlanAsync(
    AddStudentToTeacherRequest request,
    CancellationToken cancellationToken = default)
    {
        // 1. Validate request data
        if (request.studentDatas == null || !request.studentDatas.Any())
        {
            return Result.Failure<AddStudentToTeacherInPlanResponse>(StudentErrors.NoStudentsFoundInSchoolEnd);
        }

        // 2. Validate teacher exists and teaches the course
        var teacher = await _dbContext.Teachers
            .Include(t => t.TeacherCourses)  // Include the courses this teacher teaches
            .SingleOrDefaultAsync(t => t.Id == request.TeacherId, cancellationToken);

        if (teacher == null)
        {
            return Result.Failure<AddStudentToTeacherInPlanResponse>(TeacherErrors.TeacherNotFoundError);
        }


        // 3. Check if course exists and is in Plan 3
        var course = await _dbContext.Courses
            .Include(i => i.CoursesPlans)
             .ThenInclude(c => c.Plan)  // Include the plan details
            .SingleOrDefaultAsync(c => c.Id == request.courseId, cancellationToken);

        if (course == null)
        {
            return Result.Failure<AddStudentToTeacherInPlanResponse>(CourseErrors.CourseNotFoundError);
        }

        if (!course.CoursesPlans.Any(cp => cp.PlanId == 3))
        {
            return Result.Failure<AddStudentToTeacherInPlanResponse>(TeacherErrors.CourseNotInPlanError);
        }

        // 4. Check if teacher is assigned to this course
        if (!teacher.TeacherCourses.Any(tc => tc.CourseId == request.courseId))
        {
            return Result.Failure<AddStudentToTeacherInPlanResponse>(TeacherErrors.TeacherDoesNotTeachCourseError);
        }

        var response = new AddStudentToTeacherInPlanResponse();

        foreach (var item in request.studentDatas)
        {
            var student = await _dbContext.Students
                .Include(s => s.StudentCourses)
                .SingleOrDefaultAsync(s => s.Id == item.Id, cancellationToken);

            if (student == null)
            {
                response.countFailed++;
                response.Errors!.Add($"Student name {item.Name} not found.");
                continue;
            }

            // 5. Check student requirements
            if (student.PlanId != 3)
            {
                response.countFailed++;
                response.Errors!.Add($"Student {item.Name} is not enrolled in Plan 3.");
                continue;
            }
            if (!student.StudentCourses.Any(sc => sc.CourseId == request.courseId))
            {
                response.countFailed++;
                response.Errors!.Add($"Student {item.Name} is not enrolled in this course price .");
                continue;
            }

            if (student.StudentCourses.Any(sc => sc.CourseId == request.courseId && sc.TeacherId != null))
            {
                response.countFailed++;
                response.Errors!.Add($"Student {item.Name} is already enrolled in this course.");
                continue;
            }
            if (student.StudentCourses.Any(sc => sc.CourseId == request.courseId && sc.IsPayed != true))
            {
                response.countFailed++;
                response.Errors!.Add($"Student {item.Name} is not payed this course price .");
                continue;
            }

            // 6. Create student-course relationship

            student.StudentCourses.SingleOrDefault(i => i.CourseId == request.courseId)!.TeacherId = teacher.Id;

            response.countSuccess++;
        }
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding student to teacher's course");
            return Result.Failure<AddStudentToTeacherInPlanResponse>(StudentErrors.StudentNotSavedError);
        }

    }



    // display all level and semester by ( planid , academicYearId)
    public async Task<Result<AllPlansLevelsSemestersDto>> GetAllPlansLevelsSemesters(int planId, int academicYearId, CancellationToken cancellationToken)
    {
        // Get plan with study levels
        var plan = await _dbContext.Plans
            .Include(p => p.Plans_Levels)
                .ThenInclude(pl => pl.StudyLevel)
            .FirstOrDefaultAsync(p => p.Id == planId, cancellationToken);

        if (plan == null)
            return Result.Failure<AllPlansLevelsSemestersDto>(PlanErrors.PlanNotFoundError);

        // Get academic year
        var academicYear = await _dbContext.AcademicYears
            //.Include(ay => ay.academicYearSemesters)
            //    .ThenInclude(ays => ays.Semester)
            .FirstOrDefaultAsync(ay => ay.Id == academicYearId, cancellationToken);
        if (academicYear == null)
            return Result.Failure<AllPlansLevelsSemestersDto>(AcademicYearErrors.AcademicYearNotFoundError);

        var semesters = await _dbContext.Semesters.Select(i => new AllCoursesDto_StudyLevel_Semester
        {
            Id = i.Id,
            Name = i.Name
        }).ToListAsync(cancellationToken);

        var result = new AllPlansLevelsSemestersDto
        {
            planId = plan.Id,
            planName = plan.Name,
            academicYearId = academicYear.Id,
            academicYearName = $"{academicYear.StartDate.Year} - {academicYear.EndDate.Year}",
            Levels = plan.Plans_Levels
                .Select(pl => new AllCoursesDto_StudyLevel
                {
                    Id = pl.StudylevelId,
                    Name = pl.StudyLevel.Level,
                    semesters = semesters
                        .Select(ays => new AllCoursesDto_StudyLevel_Semester
                        {
                            Id = ays.Id,
                            Name = ays.Name,
                        })
                        .OrderBy(s => s.Id)
                        .ToList()
                })
                .OrderBy(l => l.Name)
                .ToList()
        };

        return Result.Success(result);
    }
    // Active or Deactivate Academic Year
    public async Task<Result<bool>> UpdateAcademicYearStatus(int academicYearId, CancellationToken cancellationToken = default)
    {
        var academicYear = await _dbContext.AcademicYears
            .SingleOrDefaultAsync(ay => ay.Id == academicYearId, cancellationToken);
        if (academicYear == null)
        {
            return Result.Failure<bool>(AcademicYearErrors.AcademicYearNotFoundError);
        }
        // Activate or Deactivate Academic Year
        academicYear.IsCurrent = !academicYear.IsCurrent;
        // If activating, deactivate all other academic years

        var otherAcademicYears = await _dbContext.AcademicYears
            .Where(ay => ay.Id != academicYearId)
            .ToListAsync(cancellationToken);
        foreach (var otherYear in otherAcademicYears)
        {
            otherYear.IsCurrent = false;
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            // _logger.LogError(ex, "Error updating academic year status");
            return Result.Failure<bool>(AcademicYearErrors.AcademicYearUpdateError);
        }
    }

    // display all Admins 
    public async Task<Result<List<AdminDisplayDto>>> GetAllAdminsAsync(int SuperAdminId, CancellationToken cancellationToken = default)
    {
        if (SuperAdminId != 111)
        {
            return Result.Failure<List<AdminDisplayDto>>(UserErrors.UnAuthorized);
        }
        var admins = await _dbContext.Admins
            .Include(a => a.User)
            .AsNoTracking()
            .Where (a => a.Id != SuperAdminId) // Exclude Super Admin from the list
            .Select(a => new AdminDisplayDto
            {
                Id = a.Id,
                Name = $"{a.User.FirstName} {a.User.SecondName} {(a.User.ThirdName ?? string.Empty)}".Trim(),
                Email = a.User.Email,
                //Photo = string.IsNullOrEmpty(a.User.Photo) ? null :
                //        $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}/GetStaticFiles/images/{a.User.Photo}",
            })
            .ToListAsync(cancellationToken);
        //if (admins == null || !admins.Any())
        //{
        //    return Result.Failure<List<AdminDisplayDto>>(UserErrors.UserNotFoundError);
        //}

        return Result.Success(admins);
    }
    // delete Admin by Id
    public async Task<Result<bool>> DeleteAdminByIdAsync(int adminId, int SuperAdminId, CancellationToken cancellationToken = default)
    {
        if (SuperAdminId != 111)
        {
            return Result.Failure<bool>(UserErrors.UnAuthorized);
        }
        var admin = await _dbContext.Admins
            .Include(a => a.User)
            .SingleOrDefaultAsync(a => a.Id == adminId, cancellationToken);
        if (admin == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }
        try
        {
            // First, delete the Admin record
            _dbContext.Admins.Remove(admin);
            // Then, delete the associated User record
            if (admin.User != null)
            {
                var userDeletionResult = await _userManager.DeleteAsync(admin.User);
                if (!userDeletionResult.Succeeded)
                {
                    return Result.Failure<bool>(UserErrors.UserDeleteError);
                }
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting admin");
            return Result.Failure<bool>(UserErrors.UserDeleteError);
        }


    }

    // Admin Deshboard Data
    public async Task<Result<AdminDeshboardDto>> GetAdminDeshboardDataAsync(CancellationToken cancellationToken = default)
    {
        var deshboardData = new AdminDeshboardDto();

        // set Total Students in each plan
        deshboardData.TotalStudentsInPlans = await _dbContext.Plans
            .Include(p => p.Students).ThenInclude(List => List.User)
            .AsNoTracking()
            .Select(p => new TotalStudnetInPlanDto
            {
                PlanName = p.Name,
                TotalStudents = p.Students.Count(s => s.IsPayed && s.User.EmailConfirmed)
            })
            .ToListAsync(cancellationToken);
        // set Total Teachers
        deshboardData.TotalTeachers = await _dbContext.Teachers
            .AsNoTracking()
            .CountAsync(t => t.IsDeleted == false, cancellationToken);

        // set Total Students in each country
        deshboardData.TotalStudentsInCountries = await _dbContext.Students
            .Include(s => s.User)
            .AsNoTracking()
            .Where(s => s.IsPayed && s.User.EmailConfirmed)
            .GroupBy(s => s.User.Country)
            .Select(g => new TotalStudentInCountryDto
            {
                Country = g.Key,
                StudentCount = g.Count()
            })
            .OrderByDescending(c => c.StudentCount)
            .ToListAsync(cancellationToken);
        // set Total Students in each study level
        deshboardData.TotalStudentInLevels = await _dbContext.StudyLevels
            .Include(sl => sl.Students).ThenInclude(s => s.User)
            .AsNoTracking()
            .Select(sl => new TotalStudentInLevelDto
            {
                LevelName = sl.Level,
                TotalStudents = sl.Students.Count(s => s.IsPayed && s.User.EmailConfirmed)
            })
            .ToListAsync(cancellationToken);


        return Result.Success(deshboardData);
    }
}
// create class AdminDeshboardDto
public class AdminDeshboardDto
{
    public int TotalTeachers { get; set; }
    public List<TotalStudnetInPlanDto> TotalStudentsInPlans { get; set; } = new();
    public List<TotalStudentInCountryDto> TotalStudentsInCountries { get; set; } = new();
    public List<TotalStudentInLevelDto> TotalStudentInLevels { get; set; } = new();
}
public class TotalStudentInLevelDto
{
    public string LevelName { get; set; } = null!;
    public int TotalStudents { get; set; }
}

public class TotalStudnetInPlanDto
{
    public string PlanName { get; set; } = null!;
    public int TotalStudents { get; set; }
}

public class TotalStudentInCountryDto
{
    public string Country { get; set; } = null!;
    public int StudentCount { get; set; }
}
