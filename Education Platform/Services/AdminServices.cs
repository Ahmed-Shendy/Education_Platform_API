
using Azure.Core;
using Education_Platform.Abstractions;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.Teacher;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Education_Platform.Settings;
using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;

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


    public async Task<Result<bool>> UpdateAdminAsync( UpdateAdmin request, CancellationToken cancellationToken = default)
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
        // add semesters
         var Addsemesters = new List<AcademicYearSemester>();
        List<int> semesters = await _dbContext.Semesters.Select(i => i.Id).Take(2).ToListAsync(cancellationToken);

        Addsemesters.Add(new AcademicYearSemester
        {
            academicYearId = academicYear.Id,
            SemesterId = semesters[0],
        });
        Addsemesters.Add(new AcademicYearSemester
        {
            academicYearId = academicYear.Id,
            SemesterId = semesters[1],
        });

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
    // add Plan
    public async Task<Result<bool>> CreatePlanAsync(CreatePlan request, CancellationToken cancellationToken = default)
    {
        var plan = new Plan
        {
            Name = request.Name,
        };
        await _dbContext.Plans.AddAsync(plan, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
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

    // delete Plan
    public async Task<Result<bool>> DeletePlanAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await _dbContext.Plans
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (plan == null)
        {
            return Result.Failure<bool>(PlanErrors.PlanNotFoundError);
        }
        try
        {
            //if (plan.Courses.Any() || plan.Students.Any() || plan.Plans_Levels.Any())
            //{
            //     return Result.Failure<bool>(PlanErrors.PlanDeleteError);
            //}
            _dbContext.Plans.Remove(plan);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting plan");
            return Result.Failure<bool>(PlanErrors.PlanDeleteError);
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
            _logger.LogError(ex, "Error deleting study level");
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
        };
        await _dbContext.StudyLevels.AddAsync(studyLevel, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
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
    public async Task<Result<bool>> AddExamAsync(CreateExam request, CancellationToken cancellationToken = default)
    {
        var exam = request.Adapt<Exam>();
        exam.Duration = request.EndTime - request.StartTime; // Calculate duration
        // save Content if provided
        if (request.Content != null && request.Content.Length > 0)
        {
            try
            {
                var birthCertPath = Path.Combine(_filesPath, request.Content.FileName);
                using var birthCertStream = File.Create(birthCertPath);
                await request.Content.CopyToAsync(birthCertStream, cancellationToken);
                exam.Content = request.Content.FileName;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error uploading Exam");
                return Result.Failure<bool>(ExamErrors.ExamNotSave);
            }
        }
        else
        {
            exam.Content = string.Empty; // Handle case where no content is provided
        }
        await _dbContext.Exams.AddAsync(exam, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // Update Exam
    public async Task<Result<bool>> UpdateExamAsync(UpdateExam request, CancellationToken cancellationToken = default)
    {
        var exam = await _dbContext.Exams
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        if (exam == null)
        {
            return Result.Failure<bool>(ExamErrors.ExamNotFoundError);
        }
        // Update properties
        var content = exam.Content;
        exam = request.Adapt(exam);
        exam.Duration = request.EndTime - request.StartTime; // Calculate duration
        // save Content if provided
        if (request.Content != null && request.Content.Length > 0)
        {
            try
            {
                // Delete old file if exists
                if (!string.IsNullOrEmpty(exam.Content))
                {
                    var oldFilePath = Path.Combine(_filesPath, exam.Content);
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }
                // Save new file
                var birthCertPath = Path.Combine(_filesPath, request.Content.FileName);
                using var birthCertStream = File.Create(birthCertPath);
                await request.Content.CopyToAsync(birthCertStream, cancellationToken);
                exam.Content = request.Content.FileName;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error uploading Exam");
                return Result.Failure<bool>(ExamErrors.ExamNotSave);
            }
        }
        else
        {
            exam.Content = content; // Keep old content if no new file is provided
        }
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating exam");
            return Result.Failure<bool>(ExamErrors.ExamUpdateError);
        }
    }
    // delete Exam
    public async Task<Result<bool>> DeleteExamAsync(int id, CancellationToken cancellationToken = default)
    {
        var exam = await _dbContext.Exams
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (exam == null)
        {
            return Result.Failure<bool>(ExamErrors.ExamNotFoundError);
        }
        try
        {
            // Delete file if exists
            if (!string.IsNullOrEmpty(exam.Content))
            {
                var filePath = Path.Combine(_filesPath, exam.Content);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            _dbContext.Exams.Remove(exam);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting exam");
            return Result.Failure<bool>(ExamErrors.ExamDeleteError);
        }
    }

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
    //add Teacher to Semester
    //public async Task<Result<bool>> AddTeacherToSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default)
    //{
    //    var teacher = await _dbContext.Teachers
    //        .AnyAsync(t => t.Id == teacherId, cancellationToken);
    //    if (!teacher)
    //    {
    //        return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
    //    }
    //    var semester = await _dbContext.Semesters
    //        .AnyAsync(s => s.Id == semesterId, cancellationToken);
    //    if (!semester)
    //    {
    //        return Result.Failure<bool>(SemesterErrors.SemesterNotFoundError);
    //    }
    //    var teacherSemester = new TeacherSemester
    //    {
    //        TeacherId = teacherId,
    //        SemesterId = semesterId
    //    };
    //    await _dbContext.TeacherSemesters.AddAsync(teacherSemester, cancellationToken);
    //    await _dbContext.SaveChangesAsync(cancellationToken);
    //    return Result.Success(true);
    //}
    //add Teacher to Course
    public async Task<Result<bool>> AddTeacherToCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default)
    {
        var teacher = await _dbContext.Teachers
           .AnyAsync(t => t.Id == teacherId, cancellationToken);
        if (!teacher)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        var course = await _dbContext.Courses
            .AnyAsync(c => c.Id == courseId, cancellationToken);
        if (!course)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        var teacherCourse = new TeacherCourse
        {
            TeacherId = teacherId,
            CourseId = courseId
        };
        await _dbContext.TeacherCourses.AddAsync(teacherCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // add ScheduleTeacherCourse
    public async Task<Result<bool>> AddLecToScheduleAsync(AddScheduleLec request, CancellationToken cancellationToken = default)
    {
        // Check if the course exists
        var courseExists = await _dbContext.Courses
            .AnyAsync(c => c.Id == request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        // Check if the teacher exists
        var teacherExists = await _dbContext.Teachers
            .AnyAsync(t => t.Id == request.TeacherId, cancellationToken);
        if (!teacherExists)

        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        // Check if the schedule exists
        var scheduleExists = await _dbContext.AcademicSchedules
            .SingleOrDefaultAsync(s => s.Id == request.ScheduleId, cancellationToken);
        if (scheduleExists == null)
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
            .AnyAsync(stc => stc.ScheduleId == request.ScheduleId &&
                             stc.StartTime < request.EndTime &&
                             stc.EndTime > request.StartTime, cancellationToken);
        if (overlappingSchedules)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleTimeError);
        }
        // Check if the teacher is Available for the schedule at this time
        var Teacher = await _dbContext.Teachers.Include(i => i.ScheduleTeacherCourses).ThenInclude(s => s.Schedule)
            .FirstOrDefaultAsync(t => t.Id == request.TeacherId, cancellationToken);
        var teacherAvailable = Teacher!.ScheduleTeacherCourses.Where(t => t.StartTime < request.EndTime &&
                             t.EndTime > request.StartTime && t.Schedule.Date == scheduleExists.Date).ToList();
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
        // Check if the course exists
        var courseExists = await _dbContext.Courses
            .AnyAsync(c => c.Id == request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        // Check if the teacher exists
        var teacherExists = await _dbContext.Teachers
            .AnyAsync(t => t.Id == request.TeacherId, cancellationToken);
        if (!teacherExists)

        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        // Check if the schedule exists
        var scheduleExists = await _dbContext.AcademicSchedules
            .SingleOrDefaultAsync(s => s.Id == request.ScheduleId, cancellationToken);
        if (scheduleExists == null)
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
            .AnyAsync(stc => stc.ScheduleId == request.ScheduleId &&
                             stc.StartTime < request.EndTime &&
                             stc.EndTime > request.StartTime, cancellationToken);
        if (overlappingSchedules)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleTimeError);
        }
        // Check if the teacher is Available for the schedule at this time
        var Teacher = await _dbContext.Teachers.Include(i => i.ScheduleTeacherCourses).ThenInclude(s => s.Schedule)
            .FirstOrDefaultAsync(t => t.Id == request.TeacherId, cancellationToken);
        var teacherAvailable = Teacher!.ScheduleTeacherCourses.Where(t => t.StartTime < request.EndTime &&
                             t.EndTime > request.StartTime && t.Schedule.Date == scheduleExists.Date).ToList();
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
        var school_class_id_check = await _dbContext.school_Classes.AnyAsync(i => i.Id == request.School_ClassId);
        if (!school_class_id_check)
        {
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        // Check if the course exists
        var school_ClassesExists = await _dbContext.school_Classes
            .AnyAsync(c => c.Id == request.School_ClassId, cancellationToken);
        if (!school_ClassesExists)
        {
            return Result.Failure<bool>(SchoolClassErrors.NoSchoolClassesFoundError);
        }
        // Check if the teacher exists
        var SemestersExists = await _dbContext.Semesters
            .AnyAsync(t => t.Id == request.SemesterId, cancellationToken);
        if (!SemestersExists)
        {
            return Result.Failure<bool>(SemesterErrors.SemesterNotFoundError);
        }
        // Check if the schedule date is valid
        var ScheduleDate = await _dbContext.AcademicSchedules
            .AnyAsync(s => s.Date == request.Date, cancellationToken);
        if (ScheduleDate)
        {
            return Result.Failure<bool>(AcademicScheduleErrors.InvalidScheduleDateError);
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
        schedule.Name = request.Name;
        schedule.Date = request.Date;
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
    public async Task<Result<List<StudentApplication>>> GetAllStudentsApplicationsAsync(CancellationToken cancellationToken = default)
    {
        var students = await _dbContext.Students
            .Include(i => i.Stage)
            .Include(s => s.User)
            .Include(s => s.StudyLevel)
            .Where(s => !s.User.EmailConfirmed).ToListAsync(cancellationToken);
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
                Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
                Photo = string.IsNullOrEmpty(s.User.Photo) ? null
                    : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/GetStaticFiles/images/{s.User.Photo}",
                Stage = s.Stage!.Name,
                Study_Level = s.StudyLevel!.Level,
            }).ToList();

        return Result.Success(result);
    }
    // delete Student Application
    public async Task<Result<bool>> RejectionStudentApplicationAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include(s => s.User)
            .Include(i => i.Parent)
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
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
            // Delete user account
            if (student.User != null)
            {
                _dbContext.Users.Remove(student.User);
            }
            // Delete student record
            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // sent reject email to student
            var Email = student.Parent?.User?.Email ?? student.User!.Email;
            var name = $"{student.User!.FirstName} {student.User.SecondName} {(student.User.ThirdName != null ? student.User.ThirdName : string.Empty)}".Trim();
            var emailContent = $"Dear{student.User.SecondName}, \r\n\r\nThank you for submitting {student.User.FirstName} {student.User.SecondName}'s application to Edu-Smart. After careful review, we regret to inform you that we cannot approve the application at this time.";
            var Subject = $" Application Decision {name}";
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
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        // Confirm user email
        student.User.EmailConfirmed = true;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);


            // send email to student or parent
            var Email = student.Parent?.User?.Email ?? student.User!.Email;
            var name = $"{student.User!.FirstName} {student.User.SecondName} {(student.User.ThirdName != null ? student.User.ThirdName : string.Empty)}".Trim();
            var emailContent = $"Welcome {student.User.SecondName}, \r\n\r\nWe are pleased to inform you that {student.User.FirstName} {student.User.SecondName}'s application to Edu-Smart has been approved.";
            var Subject = $" Application Approved {name} -  at Edu-Smart";
            BackgroundJob.Enqueue(() => emailService.SendEmailAsync(Email, Subject, emailContent));
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting student application");
            return Result.Failure<bool>(UserErrors.UserUpdateError);
        }
    }


    // Get all School_Classes
    //public async Task<Result<List<>>> GetAllSchoolClassesAsync(CancellationToken cancellationToken = default)
    //{
    //    var schoolClasses = await _dbContext.school_Classes.ToListAsync(cancellationToken);
    //    if (schoolClasses == null || !schoolClasses.Any())
    //    {
    //        return Result.Failure<List<School_Class>>(SchoolClassErrors.NoSchoolClassesFoundError);
    //    }
    //    return Result.Success(schoolClasses);
    //}

    //// Get all Students at School_Class
    //public async Task<Result<List<>>> GetAllStudentsInSchoolClassAsync(int schoolClassId, CancellationToken cancellationToken = default)
    //{
    //    var students = await _dbContext.Students
    //        .Where(s => s.School_ClassId == schoolClassId)
    //        .ToListAsync(cancellationToken);
    //    if (students == null || !students.Any())
    //    {
    //        return Result.Failure<List<Student>>(StudentErrors.NoStudentsFoundInSchoolClass);
    //    }
    //    return Result.Success(students);
    //}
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
                            Country = worksheet.Cells[row, 3].Text.Trim(),
                            Governorate = worksheet.Cells[row, 4].Text.Trim(),

                            BirthDate = DateOnly.FromDateTime(DateTime.Parse(worksheet.Cells[row, 5].Text)),
                            // BirthDate = DateOnly.FromDateTime(DateTime.Parse(worksheet.Cells[row, 2].Text, CultureInfo.InvariantCulture)),
                            Gender = worksheet.Cells[row, 6].Text.Trim(),
                            Phone_Number = worksheet.Cells[row, 7].Text.Trim(),
                            SSN = worksheet.Cells[row, 8].Text.Trim(),
                            Email = worksheet.Cells[row, 9].Text.Trim(),
                            Password = worksheet.Cells[row, 10].Text.Trim()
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

                // انشاء الملف باسم الطالب 

                var filePath = Path.Combine(uploadPath, file.FileName);

                // حفظ الملف
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // تحديث بيانات الطالب
                if (isImage)
                {
                    user.Photo = file.FileName;
                }
                else
                {
                    user.Student!.Last_educational_qualification = file.FileName;
                }

                result.UploadedFiles.Add(new UploadedFileInfo
                {
                    OriginalName = file.FileName,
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

}

