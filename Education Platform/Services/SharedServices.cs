using Education_Platform.Abstractions;
using Education_Platform.Entity.Plans;
using Education_Platform.Entity.Shared;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace Education_Platform.Services;

public class SharedServices(

    ApplicationDbContext applicationDbContext ,
        IHttpContextAccessor httpContextAccessor) : ISharedServices
{

    private readonly ApplicationDbContext _dbcontext = applicationDbContext;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    // display All stage 
    public async Task<List<AllStage>> GetAllStagesAsync()
    {
        return _dbcontext.Stages.AsNoTracking().Adapt<List<AllStage>>();
    }
    // display All Semester
    public async Task<List<AllStage>> GetAllSemestersAsync()
    {
        return _dbcontext.Semesters.AsNoTracking().Adapt<List<AllStage>>();
    }
    // display All StudyLevel
    public async Task<List<All_Study_levels>> GetAllStudyLevelsAsync()
    {
       
        return _dbcontext.StudyLevels.AsNoTracking().Adapt<List<All_Study_levels>>();
    }
    // display All AcademicYear
    public async Task<List<All_AcademicYears>> GetAllAcademicYearsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbcontext.AcademicYears.AsNoTracking().Select(i => new All_AcademicYears
        {
            Id = i.Id,
            Date = $"{i.StartDate.Year} - {i.EndDate.Year}" ,
            IsCurrent = i.IsCurrent
        }).ToListAsync(cancellationToken); // Ensure to call ToList() to execute the query and return a list
    }

    // display All plans
    public async Task<List<All_Plans>> GetAllPlansAsync()
    {
        return _dbcontext.Plans.AsNoTracking().Adapt<List<All_Plans>>();
    }
    // display School_Class by StdyLevelId and stageId
    public async Task<List<Display_School_Class>> GetSchoolClassesByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default)
    {

        var schoolClasses = await _dbcontext.school_Classes
            .Where(sc => sc.StudyLevelId == studyLevelId).AsNoTracking()
            .ToListAsync(cancellationToken);
 

        var displayClasses = schoolClasses.Select(sc => new Display_School_Class
        {
            Id = sc.Id,
            Name = sc.Name,

        }).ToList();
        return displayClasses;
    }




    // display teacher by name
    public async Task<List<Display_Teacher>> GetTeachersByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var teachers = await _dbcontext.Teachers.Include(t => t.User)
            .Where(t => ( t.User.FirstName.Contains(name) ||
                         t.User.SecondName.Contains(name) ||
                         (t.User.ThirdName != null && t.User.ThirdName.Contains(name))  ) && t.IsDeleted == false)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var requests = _httpContextAccessor.HttpContext?.Request;
     
        return teachers.Select(t => new Display_Teacher
        {
            Id = t.Id,
            Name = $"{t.User.FirstName} {t.User.SecondName} {(t.User.ThirdName != null ? t.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{t.User.Photo}"
        }).ToList();
    }
    // display teacher by name and School_ClassId
    public async Task<List<Display_Teacher>> GetTeachersByClassIdAndNameAsync( string name , int schoolClassId, CancellationToken cancellationToken = default)
    {
        var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.TeacherCourses)
          .Where(t => ( t.User.FirstName.Contains(name) ||
                       t.User.SecondName.Contains(name) ||
                       (t.User.ThirdName != null && t.User.ThirdName.Contains(name)))                  
                       && 
                       t.TeacherCourses
                       .Where(j => j.School_ClassId == schoolClassId)
                       .Any()
          )
          .AsNoTracking()
          .ToListAsync(cancellationToken);

        var requests = _httpContextAccessor.HttpContext?.Request;

        return teachers.Select(t => new Display_Teacher
        {
            Id = t.Id,
            Name = $"{t.User.FirstName} {t.User.SecondName} {(t.User.ThirdName != null ? t.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{t.User.Photo}"
        }).ToList();
    }
    // all teachers in school class by School_ClassId
        public async Task<List<Display_Teacher>> GetTeachersByClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.TeacherCourses)
            .Where(t => t.TeacherCourses.Any(j => j.School_ClassId == schoolClassId))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var requests = _httpContextAccessor.HttpContext?.Request;

        return teachers.Select(t => new Display_Teacher
        {
            Id = t.Id,
            Name = $"{t.User.FirstName} {t.User.SecondName} {(t.User.ThirdName != null ? t.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{t.User.Photo}"
        }).ToList();
    }
    // all teachers in Study level by studyLevelId
    public async Task<List<Display_Teacher>> GetTeachersByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default)
    {
        //var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.TeacherStudyLevels)
        //    .Where(t => t.TeacherStudyLevels.Any(j => j.StudyLevelId == studyLevelId))
        //    .AsNoTracking()
        //    .ToListAsync(cancellationToken);
        var teachers = await _dbcontext.TeacherStudyLevels
            .Include(tsl => tsl.Teacher).ThenInclude(i => i.User)
           .Where(j => j.StudyLevelId == studyLevelId)
           .AsNoTracking()
           .ToListAsync(cancellationToken);

        var requests = _httpContextAccessor.HttpContext?.Request;
        return teachers.Select(tsl => new Display_Teacher
        {
            Id = tsl.Teacher.Id,
            Name = $"{tsl.Teacher.User.FirstName} {tsl.Teacher.User.SecondName} {(tsl.Teacher.User.ThirdName != null ? tsl.Teacher.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{tsl.Teacher.User.Photo}"
        }).ToList();
    }
    // all teachers  by courseId
    public async Task<List<Display_Teacher>> GetTeachersByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        //var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.TeacherCourses)
        //    .Where(t => t.TeacherCourses.Any(j => j.CourseId == courseId))
        //    .AsNoTracking()
        //    .ToListAsync(cancellationToken);

        var teachers = await _dbcontext.TeacherCourses.Include(tc => tc.Teacher).ThenInclude(i => i.User)
            .Where(j => j.CourseId == courseId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var requests = _httpContextAccessor.HttpContext?.Request;
        return teachers.Select(tc => new Display_Teacher
        {
            Id = tc.Teacher.Id,
            Name = $"{tc.Teacher.User.FirstName} {tc.Teacher.User.SecondName} {(tc.Teacher.User.ThirdName != null ? tc.Teacher.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{tc.Teacher.User.Photo}"
        }).ToList();
    }

    // display student by name
    public async Task<List<Display_Teacher>> GetStudentsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var students = await _dbcontext.Students.Include(s => s.User)
            .Where(s => ( s.User.FirstName.Contains(name) ||
                        s.User.SecondName.Contains(name) ||
                        (s.User.ThirdName != null && s.User.ThirdName.Contains(name))) && s.User.EmailConfirmed ) 
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var requests = _httpContextAccessor.HttpContext?.Request;
        return students.Select(s => new Display_Teacher
        {
            Id = s.Id,
            Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{s.User.Photo}"
        }).ToList();
    }

    // display student by School_ClassId
    public async Task<List<Display_Teacher>> GetStudentsBySchoolClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var students = await _dbcontext.Students.Include(s => s.User)
            .Where(s => s.School_ClassId == schoolClassId && s.User.EmailConfirmed)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var requests = _httpContextAccessor.HttpContext?.Request;
        return  students.Select(s => new Display_Teacher
        {
            Id = s.Id,
            Name = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
            ImageUrl = $"{requests!.Scheme}://{requests.Host}/GetStaticFiles/images/{s.User.Photo}"
        }).ToList();
    }

    // display all Job Discounts
    public async Task<List<Job_DiscountNames>> GetAllJobDiscountsName(CancellationToken cancellationToken = default)
    {
        return await _dbcontext.job_Discounts.AsNoTracking().Select(jd => new Job_DiscountNames
        {
            Id = jd.Id,
            Job = jd.Job,
        }).ToListAsync(cancellationToken);
    }
    // Display All Courses in school class by School_ClassId
    public async Task<List<Display_Course>> GetCoursesBySchoolClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var courses = await _dbcontext.TeacherCourses
            .Include(i => i.Course)
            .AsNoTracking()
            .Where(c => c.School_ClassId == schoolClassId)
            .Select( i => new Display_Course
            {
                Id = i.CourseId,
                Name = i.Course.Name,
            }).ToListAsync(cancellationToken);
        return courses;
    }

    // All courses by study level and semester
    public async Task<List<Display_Course>> GetCoursesByStudyLevelAndSemesterAsync(int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        return await _dbcontext.Courses .Include( i => i.AcademicYear)
            .Where(c => c.StudyLevelId == studyLevelId && c.SemesterId == semesterId && c.AcademicYear.IsCurrent == true)
            .AsNoTracking()
            .Select(c => new Display_Course
            {
                Id = c.Id,
                Name = c.Name,
            }).ToListAsync(cancellationToken);
    }

    // display all Schadule Time (id , name)
    public async Task<List<ScheduleTimeDTO>> GetAllScheduleTimesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbcontext.ScheduleTimes.AsNoTracking().Select(at => new ScheduleTimeDTO
        {
            Id = at.Id,
            Name = at.Name,
        }).ToListAsync(cancellationToken);
    }

}

