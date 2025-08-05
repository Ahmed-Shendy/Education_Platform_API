using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Shared;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace Education_Platform.Services;

public class CourseServices(
    IWebHostEnvironment env,
    ApplicationDbContext applicationDbContext,
    IWebHostEnvironment webHostEnvironment,
    IHttpContextAccessor httpContextAccessor,
     ILogger<AdminServices> logger
    ) : ICourseServices
{

    private readonly string _videosFolder = Path.Combine(env.WebRootPath, "videos");
    private readonly string[] _allowedExtensions = { ".mp4", ".webm", ".ogg", ".mov" };

    private readonly string _filesPath = $"{webHostEnvironment.WebRootPath}/files";
    public ApplicationDbContext _dbContext = applicationDbContext;
    public IWebHostEnvironment WebHostEnvironment  = webHostEnvironment;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly ILogger<AdminServices> _logger = logger;
 

    //public CourseServices(IWebHostEnvironment env , ApplicationDbContext applicationDbContext , IWebHostEnvironment webHostEnvironment)
    //{
    //   // _videosFolder = Path.Combine(env.WebRootPath, "videos");
    //    Directory.CreateDirectory(_videosFolder);
    //    _filesPath = $"{webHostEnvironment.WebRootPath}/files";
    //    _dbcontext = applicationDbContext;
    //    WebHostEnvironment = webHostEnvironment;
    //}


    // add Course
    public async Task<Result<bool>> CreateCourseAsync(CreateCourse request, CancellationToken cancellationToken = default)
    {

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
    // display All courses in study level by studyLevelId
    public async Task<List<Display_Course>> GetCoursesByStudyLevelAsync(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var courses = await _dbContext.Courses
            .Where(c => c.StudyLevelId == studyLevelId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return courses.Select(c => new Display_Course
        {
            Id = c.Id,
            Name = c.Name,
        }).ToList();
    }

    // display all courses by planId , studyLevelId , semesterId
    public async Task<List<Display_Courses>> GetCoursesByPlanIdAsync(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        var courses = await _dbContext.Courses
            .Include(c => c.TeacherCourses).ThenInclude(j => j.Teacher).ThenInclude(t => t.User)
            .Where(c => c.PlanId == planId && c.StudyLevelId == studyLevelId && c.SemesterId == semesterId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return courses.Select(c => new Display_Courses
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description ?? string.Empty,
            Teachers = c.TeacherCourses.Select(ct => new CourseTeacher
            {
                Id = ct.TeacherId,
                Name = $"{ct.Teacher.User.FirstName} {ct.Teacher.User.SecondName} {(ct.Teacher.User.ThirdName != null ? ct.Teacher.User.ThirdName : string.Empty)}".Trim(),
                photo = string.IsNullOrEmpty(ct.Teacher.User.Photo) ? null
                    : $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}/GetStaticFiles/images/{ct.Teacher.User.Photo}"
            }).ToList(),

        }).ToList();
    }


    // Add Course Detail
    public async Task<Result<bool>> CreateCourseDetailAsync(AddCourseDetail request, CancellationToken cancellationToken = default)
    {

        var checkCourseDetail = await _dbContext.Courses.AnyAsync(i => i.Id == request.CourseId, cancellationToken);
        if (!checkCourseDetail)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        var checkLectureExists = await _dbContext.CourseDetails
            .AnyAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture, cancellationToken);
        if (checkLectureExists)
            return Result.Failure<bool>(CourseErrors.LectureAlreadyExistsError);

        var newCourseDetail = new CourseDetail();
        newCourseDetail.CourseId = request.CourseId;
        newCourseDetail.Lecture = request.Lecture;

        // save summary file
        if (request.SummaryFile != null && request.SummaryFile.Length > 0)
        {

            var cvPath = Path.Combine(_filesPath, request.SummaryFile.FileName);
            using var cvStream = File.Create(cvPath);
            await request.SummaryFile.CopyToAsync(cvStream, cancellationToken);
            newCourseDetail.Summary = request.SummaryFile.FileName;
        }
        // save video
        if (request.videoFile != null)
        {
            var fileExtension = Path.GetExtension(request.videoFile!.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(fileExtension))
                return Result.Failure<bool>(UploadErrors.InvalidFileTypeError);

            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_videosFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.videoFile.CopyToAsync(stream);
            }

            newCourseDetail.Video = fileName;

        }
        await _dbContext.CourseDetails.AddAsync(newCourseDetail, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);

    }
    // update Course Detail
    public async Task<Result<bool>> UpdateCourseDetailAsync(AddCourseDetail request, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.CourseDetails
            .SingleOrDefaultAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture, cancellationToken);
        if (CheckCourseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        // Update summary file if provided
        if (request.SummaryFile != null && request.SummaryFile.Length > 0)
        {
            // Delete old summary file if exists
            if (!string.IsNullOrEmpty(CheckCourseDetail.Summary))
            {
                var SummaryPath = Path.Combine(_filesPath, CheckCourseDetail.Summary);
                if (File.Exists(SummaryPath))
                {
                    File.Delete(SummaryPath);
                }
            }
            var cvPath = Path.Combine(_filesPath, request.SummaryFile.FileName);
            using var cvStream = File.Create(cvPath);
            await request.SummaryFile.CopyToAsync(cvStream, cancellationToken);
            CheckCourseDetail.Summary = request.SummaryFile.FileName;
        }
        // Update video file if provided
        if (request.videoFile != null)
        {
            // Delete old video file if exists
            if (!string.IsNullOrEmpty(CheckCourseDetail.Video))
            {
                var VideoPath = Path.Combine(_videosFolder, CheckCourseDetail.Video);
                if (File.Exists(VideoPath))
                {
                    File.Delete(VideoPath);
                }
            }
            var fileExtension = Path.GetExtension(request.videoFile!.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(fileExtension))
                return Result.Failure<bool>(UploadErrors.InvalidFileTypeError);
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_videosFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.videoFile.CopyToAsync(stream);
            }
            CheckCourseDetail.Video = fileName;
        }
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }


    // Dislay course Detail
    public async Task<Result<displayCourseDetail>> GetCourseDetail(int courseId, int lec, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.CourseDetails.Include(i => i.Course)
             .SingleOrDefaultAsync(i => i.CourseId == courseId && i.Lecture == lec, cancellationToken);

        if (CheckCourseDetail == null)
            return Result.Failure<displayCourseDetail>(CourseErrors.CourseNotFoundError);

        var courseDetail = new displayCourseDetail
        {
            CourseName = CheckCourseDetail.Course.Name,
            Lecture = CheckCourseDetail.Lecture,
            SummaryFile = CheckCourseDetail.Summary ?? null,
        };
        if (courseDetail.SummaryFile != null)
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            courseDetail.SummaryFile = $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{courseDetail.SummaryFile}";
        }

        return Result.Success(courseDetail);

    }

    // get lec video 
    public async Task<Result<FileStreamResult>> GetVideoStream(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var courseDetail = await _dbContext.CourseDetails
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.CourseId == CourseId && i.Lecture == Lec, cancellationToken);
        if (courseDetail == null)
            return Result.Failure<FileStreamResult>(CourseErrors.CourseNotFoundError);

        if (string.IsNullOrEmpty(courseDetail.Video))
            return Result.Failure<FileStreamResult>(UploadErrors.FileNotFoundError);

        var videoName = courseDetail.Video;

        var filePath = Path.Combine(_videosFolder, videoName);

        if (!File.Exists(filePath))
            return Result.Failure<FileStreamResult>(UploadErrors.FileNotFoundError);

        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        var contentType = GetContentType(videoName);

        return Result.Success(new FileStreamResult(stream, contentType)
        {
            EnableRangeProcessing = true
        });

    }
  
    // Delete courseDetail
    public async Task<Result<bool>> DeleteCourseDetailAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.CourseDetails
             .SingleOrDefaultAsync(i => i.CourseId == CourseId && i.Lecture == Lec, cancellationToken);

        if (CheckCourseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);

        // Delete summary if exists
        if (!string.IsNullOrEmpty(CheckCourseDetail.Summary))
        {
            var SummaryPath = Path.Combine(_filesPath, CheckCourseDetail.Summary);
            if (File.Exists(SummaryPath))
            {
                File.Delete(SummaryPath);
            }
        }
        // Delete course if exists 
        if (!string.IsNullOrEmpty(CheckCourseDetail.Video))
        {
            var VideoPath = Path.Combine(_filesPath, CheckCourseDetail.Video);
            if (File.Exists(VideoPath))
            {
                File.Delete(VideoPath);
            }
        }


        _dbContext.CourseDetails.Remove(CheckCourseDetail);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }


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




    private string GetContentType(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            ".ogg" => "video/ogg",
            ".mov" => "video/quicktime",
            _ => "application/octet-stream"
        };
    }


}
