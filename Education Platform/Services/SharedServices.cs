using Education_Platform.Abstractions;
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
            Date = $"{i.StartDate.Year} - {i.EndDate.Year}" 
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
            .Where(t => t.User.FirstName.Contains(name) ||
                         t.User.SecondName.Contains(name) ||
                         (t.User.ThirdName != null && t.User.ThirdName.Contains(name)))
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
    public async Task<List<Display_Teacher>> GetTeachersBySchoolClassIdAsync( string name , int schoolClassId, CancellationToken cancellationToken = default)
    {
        var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.teaherAndSchoolClasses)
          .Where(t => ( t.User.FirstName.Contains(name) ||
                       t.User.SecondName.Contains(name) ||
                       (t.User.ThirdName != null && t.User.ThirdName.Contains(name)))                  
                       && 
                       t.teaherAndSchoolClasses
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
        public async Task<List<Display_Teacher>> GetTeachersBySchoolClassIdAsync(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.teaherAndSchoolClasses)
            .Where(t => t.teaherAndSchoolClasses.Any(j => j.School_ClassId == schoolClassId))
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
        var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.TeacherStudyLevels)
            .Where(t => t.TeacherStudyLevels.Any(j => j.StudyLevelId == studyLevelId))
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
    // all teachers  by courseId
    public async Task<List<Display_Teacher>> GetTeachersByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        var teachers = await _dbcontext.Teachers.Include(t => t.User).Include(i => i.TeacherCourses)
            .Where(t => t.TeacherCourses.Any(j => j.CourseId == courseId))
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
    // display All courses in study level by studyLevelId
    public async Task<List<Display_Course>> GetCoursesByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var courses = await _dbcontext.Courses
            .Where(c => c.StudyLevelId == studyLevelId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return courses.Select(c => new Display_Course
        {
            Id = c.Id,
            Name = c.Name,
        }).ToList();
    }
    // display student by name
    public async Task<List<Display_Teacher>> GetStudentsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var students = await _dbcontext.Students.Include(s => s.User)
            .Where(s => s.User.FirstName.Contains(name) ||
                        s.User.SecondName.Contains(name) ||
                        (s.User.ThirdName != null && s.User.ThirdName.Contains(name)))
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
            .Where(s => s.School_ClassId == schoolClassId)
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

}
