
using Education_Platform.Entity.Teacher;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Education_Platform.Services;

public class AdminServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    IWebHostEnvironment webHostEnvironment,
    ILogger<AdminServices> logger) : IAdminServices
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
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
        var semesters = new List<Semester>();
        for (int i = 1; i <= 2; i++)
        {
            semesters.Add(new Semester
            {
                Name = $"Semester {i}",
                AcademicYear = academicYear,
            });
        }
        await _dbContext.AcademicYears.AddAsync(academicYear, cancellationToken); 
        await _dbContext.Semesters.AddRangeAsync(semesters, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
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

    // add School_Class
    public async Task<Result<bool>> CreateSchoolClassAsync(CreateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var schoolClass = new School_Class
        {
            Name = request.Name,
            Capacity = request.Capacity,
            StudyLevelId = request.StudyLevelId, // Assuming StudyLevelId is part of CreateSchoolClass
        };
        await _dbContext.school_Classes.AddAsync(schoolClass, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // update School_Class
    public async Task<Result<bool>> UpdateSchoolClassAsync(UpdateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var schoolClass = await _dbContext.school_Classes
            .FirstOrDefaultAsync(sc => sc.Id == request.Id, cancellationToken);
        if (schoolClass == null)
        {
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        // Update properties
        schoolClass.Name = request.Name;
        schoolClass.Capacity = request.Capacity;
        schoolClass.StudyLevelId = request.StudyLevelId; // Assuming StudyLevelId is part of UpdateSchoolClass
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating school class");
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassUpdateError);
        }
    }
    // delete School_Class
    public async Task<Result<bool>> DeleteSchoolClassAsync(int id, CancellationToken cancellationToken = default)
    {
        var schoolClass = await _dbContext.school_Classes
            .FirstOrDefaultAsync(sc => sc.Id == id, cancellationToken);
        if (schoolClass == null)
        {
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        try
        {
            _dbContext.school_Classes.Remove(schoolClass);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting school class");
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassDeleteError);
        }
    }

    // add Course
    public async Task<Result<bool>> CreateCourseAsync(CreateCourse request, CancellationToken cancellationToken = default)
    {
        //var course = new Course
        //{
        //    Name = request.Name,
        //    Description = request.Description ?? string.Empty,
        //    StudyLevelId = request.StudyLevelId, // Assuming StudyLevelId is part of CreateCourse
        //    StageId = request.StageId, // Assuming StageId is part of CreateCourse

        //};
        var course = request.Adapt<Course>();
        var AcademicYearCourse = new AcademicYearCourse
        {
            Course = course,
            AcademicYearId = request.AcademicYearId // Assuming AcademicYearId is part of CreateCourse
        };
        course.AcademicYearCourses.Add(AcademicYearCourse);
        await _dbContext.Courses.AddAsync(course, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // update Course
    public async Task<Result<bool>> UpdateCourseAsync(UpdateCourse request, CancellationToken cancellationToken = default)
    {
        var course = await _dbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        // Update properties
        //course.Name = request.Name;
        //course.Description = request.Description;
        //course.StudyLevelId = request.StudyLevelId; // Assuming StudyLevelId is part of UpdateCourse
        //course.AcademicYearId = request.AcademicYearId; // Assuming AcademicYearId is part of UpdateCourse
        course = request.Adapt(course);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating course");
            return Result.Failure<bool>(CourseErrors.CourseUpdateError);
        }
    }

    // Add Course to plan 
    public async Task<Result<bool>> AddCourseToPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var course = await _dbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        var plan = await _dbContext.Plans
            .AnyAsync(p => p.Id == planId, cancellationToken);
        if (!plan)
        {
            return Result.Failure<bool>(PlanErrors.PlanNotFoundError);
        }
        course.PlanId = planId; // Assuming Course has a PlanId property
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Delete Course from plan
    public async Task<Result<bool>> DeleteCourseFromPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var planCourse = await _dbContext.Courses
            .FirstOrDefaultAsync(pc => pc.Id == courseId && pc.PlanId == planId, cancellationToken);
        if (planCourse == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        try
        {
            planCourse.PlanId = null; // Remove course from plan by setting PlanId to null
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting course from plan");
            return Result.Failure<bool>(CourseErrors.CourseDeleteError);
        }
    }
    // delete Course
    public async Task<Result<bool>> DeleteCourseAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _dbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        try
        {
            _dbContext.Courses.Remove(course);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting course");
            return Result.Failure<bool>(CourseErrors.CourseDeleteError);
        }
    }
    // add CourseDetail
    //public async Task<Result<bool>> CreateCourseDetailAsync(CreateCourseDetail request, CancellationToken cancellationToken = default)
    //{
    //    var courseDetail = new CourseDetail
    //    {
    //        CourseId = request.CourseId,
    //        Description = request.Description,
    //        Duration = request.Duration,
    //        Price = request.Price,
    //    };
    //    await _dbContext.CourseDetails.AddAsync(courseDetail, cancellationToken);
    //    await _dbContext.SaveChangesAsync(cancellationToken);
    //    return Result.Success(true);
    //}

    // add Course to AcademicYear
    public async Task<Result<bool>> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default)
    {
        var course = await _dbContext.Courses
            .AnyAsync(c => c.Id == courseId, cancellationToken);
        if (!course)
            {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        var academicYear = await _dbContext.AcademicYears
            .AnyAsync(ay => ay.Id == academicYearId, cancellationToken);
        if (!academicYear)
        {
            return Result.Failure<bool>(AcademicYearErrors.AcademicYearNotFoundError);
        }
        // Check if the course is already associated with the academic year
        var existingAssociation = await _dbContext.AcademicYearCourses
            .AnyAsync(ayc => ayc.CourseId == courseId && ayc.AcademicYearId == academicYearId, cancellationToken);
        if (existingAssociation)
        {
            return Result.Failure<bool>(AcademicYearErrors.CourseAlreadyExistsInAcademicYear);
        }

        var academicYearCourse = new AcademicYearCourse
        {
            CourseId = courseId,
            AcademicYearId = academicYearId
        };
        await _dbContext.AcademicYearCourses.AddAsync(academicYearCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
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
        if (!Teacher )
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
    public async Task<Result<bool>> AddTeacherToSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default)
    {
        var teacher = await _dbContext.Teachers
            .AnyAsync(t => t.Id == teacherId, cancellationToken);
        if (!teacher)
        {
            return Result.Failure<bool>(TeacherErrors.TeacherNotFoundError);
        }
        var semester = await _dbContext.Semesters
            .AnyAsync(s => s.Id == semesterId, cancellationToken);
        if (!semester)
        {
            return Result.Failure<bool>(SemesterErrors.SemesterNotFoundError);
        }
        var teacherSemester = new TeacherSemester
        {
            TeacherId = teacherId,
            SemesterId = semesterId
        };
        await _dbContext.TeacherSemesters.AddAsync(teacherSemester, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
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
        //var teacherAvailable = await _dbContext.ScheduleTeacherCourses
        //    .AnyAsync(stc => stc.TeacherId == request.TeacherId &&
        //                     stc.StartTime < request.EndTime &&
        //                     stc.EndTime > request.StartTime, cancellationToken);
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
    //// Add Student By Exal Sheet
    //public async Task<Result<bool>> AddStudentsByExcelAsync(IFormFile file, CancellationToken cancellationToken = default)
    //{
    //    if (file == null || file.Length == 0)
    //    {
    //        return Result.Failure<bool>(StudentErrors.StudentFileNullError);
    //    }
    //    try
    //    {
    //        using var stream = new MemoryStream();
    //        await file.CopyToAsync(stream, cancellationToken);
    //        stream.Position = 0;
    //        using var reader = ExcelReaderFactory.CreateReader(stream);
    //        var students = new List<Student>();
    //        while (reader.Read())
    //        {
    //            // Assuming the first column is Name and second is Email
    //            var student = new Student
    //            {
    //                Name = reader.GetString(0),
    //                Email = reader.GetString(1),
    //                // Add other properties as needed
    //            };
    //            students.Add(student);
    //        }
    //        await _dbContext.Students.AddRangeAsync(students, cancellationToken);
    //        await _dbContext.SaveChangesAsync(cancellationToken);
    //        return Result.Success(true);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error adding students from Excel file");
    //        return Result.Failure<bool>(StudentErrors.StudentFileProcessingError);
    //    }
    //}
    //// Get All Problems From user
    //public async Task<Result<List<Problem>>> GetAllProblemsAsync(CancellationToken cancellationToken = default)
    //{
    //    var problems = await _dbContext.Problems.ToListAsync(cancellationToken);
    //    if (problems == null || !problems.Any())
    //    {
    //        return Result.Failure<List<Problem>>(ProblemErrors.NoProblemsFound);
    //    }
    //    return Result.Success(problems);
    //}
    //// Delete Problem
    //public async Task<Result<bool>> DeleteProblemAsync(int id, CancellationToken cancellationToken = default)
    //{
    //    var problem = await _dbContext.Problems
    //        .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    //    if (problem == null)
    //    {
    //        return Result.Failure<bool>(ProblemErrors.ProblemNotFound);
    //    }
    //    try
    //    {
    //        _dbContext.Problems.Remove(problem);
    //        await _dbContext.SaveChangesAsync(cancellationToken);
    //        return Result.Success(true);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error deleting problem");
    //        return Result.Failure<bool>(ProblemErrors.ProblemDeleteError);
    //    }
    //}
}

