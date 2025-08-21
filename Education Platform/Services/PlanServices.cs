using Education_Platform.Entity.Plans;
using Education_Platform.Entity.Shared;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.EntityFrameworkCore;
using MimeKit.Cryptography;

namespace Education_Platform.Services;

public class PlanServices(ApplicationDbContext applicationDbContext ,
        IHttpContextAccessor httpContextAccessor,
    ILogger<AdminServices> logger) : IPlanServices
{
    private readonly ApplicationDbContext _dbcontext = applicationDbContext;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly ILogger<AdminServices> _logger = logger;



    // add Plan
    public async Task<Result<bool>> CreatePlanAsync(CreatePlan request, CancellationToken cancellationToken = default)
    {
        var plan = new Plan
        {
            Name = request.Name,
            Description = request.Description
        };
        await _dbcontext.Plans.AddAsync(plan, cancellationToken);
        await _dbcontext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // delete Plan
    public async Task<Result<bool>> DeletePlanAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await _dbcontext.Plans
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
            _dbcontext.Plans.Remove(plan);
            await _dbcontext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
           // _logger.LogError(ex, "Error deleting plan");
            return Result.Failure<bool>(PlanErrors.PlanDeleteError);
        }
    }

    // Update Plan
    public async Task<Result<bool>> UpdatePlanAsync(All_Plans request , CancellationToken cancellationToken = default)
    {
        var plan = await _dbcontext.Plans.SingleOrDefaultAsync(i => i.Id == request.Id, cancellationToken);
        if (plan == null)
            return Result.Failure<bool>(PlanErrors.PlanNotFoundError);
        plan = request.Adapt(plan);
        await _dbcontext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // plan Details (all study level in each plan and final price)
    public async Task<Result<List<PlanDetails>>> GetPlanDetailsAsync(int planId, CancellationToken cancellationToken = default)
    {

       

        var plans = await _dbcontext.Plans
            .Include(p => p.Plans_Levels)
                .ThenInclude(pl => pl.StudyLevel)
                    .ThenInclude(sl => sl.Stage)
            .AsNoTracking()
            .Where(i => i.Id == planId)
            .Select(p => new PlanDetails
            {
                PlanId = p.Id,
                PlanName = p.Name,
                Description = p.Description,
                StudyLevels = p.Plans_Levels.Select(pl => new StudyLevelPriceDetail
                {
                    Descount = pl.Discount, // Assuming Discount is a property in Plan_Levels
                    StudyLevelName = pl.StudyLevel.Level,
                    StageName = pl.StudyLevel.Stage != null ? pl.StudyLevel.Stage.Name : string.Empty,
                    OldPrice = pl.Price,
                    FinalPrice = pl.FinalPrice
                }).OrderBy(b => b.StudyLevelName).ToList()
            })
            .ToListAsync(cancellationToken);
        if (plans == null || plans.Count == 0)
            return Result.Failure<List<PlanDetails>>(PlanErrors.PlanNotFoundError);

        return Result.Success(plans);
    }
    //  plan Details (all study level ) in onlin coureses plan
    public async Task<Result<List<OnlinCoursePlanDetails>>> GetOnlinCoursesPlanLevelsAsync(int planId, CancellationToken cancellationToken = default)
    {
        var plans = await _dbcontext.Plans
            .Include(p => p.Plans_Levels)
                .ThenInclude(pl => pl.StudyLevel)
                    .ThenInclude(sl => sl.Stage)
            .AsNoTracking()
            .Where(i => i.Id == planId ) // Assuming IsOnlineCoursesPlan is a property to filter online courses plans
            .Select(p => new OnlinCoursePlanDetails
            {
                PlanId = p.Id,
                PlanName = p.Name,
                Description = p.Description,
                AllLevels = p.Plans_Levels.Select(pl => new AllLevelsInPlan
                {
                    LevelId = pl.StudyLevel.Id,
                    LevelName = pl.StudyLevel.Level,
                }).OrderBy(b => b.LevelName).ToList()
            })
            .ToListAsync(cancellationToken);
        if (plans == null || plans.Count == 0)
            return Result.Failure<List<OnlinCoursePlanDetails>>(PlanErrors.PlanNotFoundError);
        return Result.Success(plans);
    }
    // Get all courses in study level in plan onlin courses
    public async Task<Result<PlanCourseDetails>> GetCoursesInStudyLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default)
    {
        var plan = await _dbcontext.Plans
            .FirstOrDefaultAsync(p => p.Id == planId, cancellationToken);
        if (plan == null)
            return Result.Failure<PlanCourseDetails>(PlanErrors.PlanNotFoundError);

        var courses = await _dbcontext.Courses
            .Include(c => c.TeacherCourses).ThenInclude(j => j.Teacher).ThenInclude(t => t.User)
            .Include(c => c.StudyLevel)
            .Include(c => c.CoursesPlans)//.ThenInclude(p => p.Plan)
            .Where(c => c.CoursesPlans.Any(cp => cp.PlanId == planId) && c.StudyLevelId == studyLevelId )
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (courses == null || courses.Count == 0)
            return Result.Failure<PlanCourseDetails>(PlanErrors.PlanNotFoundError);

        var result = new PlanCourseDetails
        {
            PlanName = plan.Name,
            LevelName = courses.FirstOrDefault()?.StudyLevel?.Level ?? string.Empty,
            Courses = courses.Select(co => new OnlineCourseDetails
            {
                CourseId = co.Id,
                CourseName = co.Name,
                Description = co.Description ,
                SemesterId = co.SemesterId ,
                Price = co.Price,
                Discount = co.DiscountPercentage,
                Teachers = co.TeacherCourses.Select(ct => new CourseTeacher
                {
                    Id = ct.TeacherId,
                    Name = $"{ct.Teacher.User.FirstName} {ct.Teacher.User.SecondName} {(ct.Teacher.User.ThirdName != null ? ct.Teacher.User.ThirdName : string.Empty)}".Trim(),
                    photo = string.IsNullOrEmpty(ct.Teacher.User.Photo) ? null
                        : $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}/GetStaticFiles/images/{ct.Teacher.User.Photo}"
                }).ToList(),
            }).OrderBy(j => j.SemesterId).ToList(),
            
        };

        return Result.Success(result);
    }


    // Delete plan Level
    public async Task<Result<bool>> DeletePlanLevelAsync(int planId , int studyLevelId, CancellationToken cancellationToken = default)
    {
        var planLevel = await _dbcontext.plans_Levels
            .FirstOrDefaultAsync(p => p.PlanId == planId && p.StudylevelId == studyLevelId, cancellationToken);
        if (planLevel == null)
        {
            return Result.Failure<bool>(PlanErrors.PlanLevelNotFoundError);
        }
        try
        {
            _dbcontext.plans_Levels.Remove(planLevel);
            await _dbcontext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
          //  _logger.LogError(ex, "Error deleting plan level");
            return Result.Failure<bool>(PlanErrors.PlanLevelDeleteError);
        }
    }


}
