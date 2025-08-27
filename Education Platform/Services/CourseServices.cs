using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Plans;
using Education_Platform.Entity.Shared;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using Org.BouncyCastle.Bcpg.Sig;
using System.Collections.Generic;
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
    private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

    //private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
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

        var academicYear = await _dbContext.AcademicYears
            .AsNoTracking()
            .FirstOrDefaultAsync(ay => ay.IsCurrent, cancellationToken);
        if(academicYear == null)
            return Result.Failure<bool>(CourseErrors.NoAcademicYearActiveError);

        var course = request.Adapt<Course>();
        course.AcademicYearId = academicYear.Id; // Assuming AcademicYearId is part of CreateCourse
        // add course to plan 

        var coursesPlans = new List<CoursesPlan>();
        foreach (var planId in request.Plans)
        {
            var plancourse = new CoursesPlan
            {
                Course = course,
                PlanId = planId  // Assuming PlanId is part of CreateCourse
            };
            coursesPlans.Add(plancourse);
            
        }
       
        await _dbContext.Courses.AddAsync(course, cancellationToken);
        await _dbContext.coursesPlans.AddRangeAsync(coursesPlans, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Course info to update 
    public async Task<Result<UpdateCourseInfo>> GetCourseForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _dbContext.Courses
            .Include( i=> i.AcademicYear)
            .Include(i => i.Stage)
            .Include(i => i.StudyLevel)
            .Include(i => i.Semester)
            .Include (i => i.CoursesPlans)
                .ThenInclude(j => j.Plan)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (course == null)
        {
            return Result.Failure<UpdateCourseInfo>(CourseErrors.CourseNotFoundError);
        }
        var updateCourse = course.Adapt<UpdateCourseInfo>();
        updateCourse.AcademicYearName =  $"{course.AcademicYear!.StartDate} - {course.AcademicYear!.EndDate}"; // Assuming AcademicYearId is part of UpdateCourseInfo
        updateCourse.StageName = course.Stage?.Name ?? string.Empty; // Assuming StageId is part of UpdateCourseInfo
        updateCourse.SemesterName = course.Semester?.Name ?? string.Empty; // Assuming SemesterId is part of UpdateCourseInfo
        updateCourse.StudyLevelName = course.StudyLevel?.Level ?? string.Empty; // Assuming StudyLevelId is part of UpdateCourseInfo
       
        updateCourse.plans = course.CoursesPlans.Select(cp => new UpdateCoursePlans
        {
            Id = cp.PlanId,
            Name = cp.Plan.Name
        }).ToList(); // Assuming Course has a Plan navigation property
        return Result.Success(updateCourse);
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

        course = request.Adapt(course);
        course.AcademicYearId = request.AcademicYearId; // Assuming AcademicYearId is part of UpdateCourse
        // update course plans
        var existingPlans = await _dbContext.coursesPlans
            .Where(cp => cp.CourseId == course.Id)
            .ToListAsync(cancellationToken);
        // Remove plans that are no longer associated with the course
        foreach (var existingPlan in existingPlans)
        {
            if (!request.Plans.Contains(existingPlan.PlanId))
            {
                _dbContext.coursesPlans.Remove(existingPlan);
            }
        }
        await _dbContext.SaveChangesAsync(cancellationToken);
        // Add new plans that are associated with the course
        var CoursePlans = new List<CoursesPlan>();
        foreach (var planId in request.Plans)
        {
           
            if (!existingPlans.Any(cp => cp.PlanId == planId))
            {
                var newCoursePlan = new CoursesPlan
                {
                    CourseId = course.Id,
                    PlanId = planId
                };
                CoursePlans.Add(newCoursePlan);
                
            }
        }

        try
        {
            if (CoursePlans.Count > 0)
            {
                await _dbContext.coursesPlans.AddRangeAsync(CoursePlans, cancellationToken);
            }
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
            .Include(i =>i.CoursesPlans)
             .ThenInclude(c => c.Plan) // Assuming Course has a Plan navigation property
            .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        // Check if the course is already associated with the plan
        if (course.CoursesPlans.Any(cp => cp.PlanId == planId))
        {
            return Result.Failure<bool>(PlanErrors.CourseAlreadyExistsInPlanError);
        }
        var plan = await _dbContext.Plans
            .AnyAsync(p => p.Id == planId, cancellationToken);
        if (!plan)
        {
            return Result.Failure<bool>(PlanErrors.PlanNotFoundError);
        }
        var coursePlan = new CoursesPlan
        {
            CourseId = courseId,
            PlanId = planId
        };
        await _dbContext.coursesPlans.AddAsync(coursePlan, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Delete Course from plan
    public async Task<Result<bool>> DeleteCourseFromPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var planCourse = await _dbContext.coursesPlans
            .FirstOrDefaultAsync(pc => pc.CourseId == courseId && pc.PlanId == planId, cancellationToken);
        if (planCourse == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        try
        {
            _dbContext.coursesPlans.Remove(planCourse);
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
    // get any courses by planId , studyLevelId , semesterId in active year

    public async Task<List<Display_Course>> GetAnyCoursesNameAsync(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        var courses = await _dbContext.Courses
            .Include(c => c.CoursesPlans).ThenInclude(p => p.Plan)
            .Where(c => c.CoursesPlans.Any(co => co.PlanId == planId) && 
            c.StudyLevelId == studyLevelId && c.SemesterId == semesterId && c.AcademicYear!.IsCurrent == true )
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return courses.Select(c => new Display_Course
        {
            Id = c.Id,
            Name = c.Name,
        }).ToList();
    }

    // display all courses by planId , studyLevelId , semesterId and AcademicYearId
    public async Task<List<AllCoursesDto_StudyLevel_Semester_Course>> GetCoursesByPlanIdAsync(int planId, int studyLevelId, int semesterId,int AcademicYearId, CancellationToken cancellationToken = default)
    {
        var courses = await _dbContext.Courses
            .Include(c => c.TeacherCourses).ThenInclude(j => j.Teacher).ThenInclude(t => t.User)
            .Include(c => c.CoursesPlans) .ThenInclude(p => p.Plan)
            .Where(c => c.CoursesPlans.Any(co => co.PlanId == planId) && 
            c.StudyLevelId == studyLevelId && c.SemesterId == semesterId && c.AcademicYearId == AcademicYearId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return courses.Select(c => new AllCoursesDto_StudyLevel_Semester_Course
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description ?? string.Empty,
            DiscountPercentage = c.DiscountPercentage,
            OldPrice = c.Price,
            FinalPrice = c.Price - (c.Price * c.DiscountPercentage),
            coursesInPlans = c.CoursesPlans.Select(cp => new CoursesInPlan
            {
                PlanId = cp.PlanId,
                PlanName = cp.Plan.Name
            }).ToList(),
            Teachers = c.TeacherCourses.Select(ct => new CourseTeacher
            {
                Id = ct.TeacherId,
                Name = $"{ct.Teacher.User.FirstName} {ct.Teacher.User.SecondName} {(ct.Teacher.User.ThirdName != null ? ct.Teacher.User.ThirdName : string.Empty)}".Trim(),
                photo = string.IsNullOrEmpty(ct.Teacher.User.Photo) ? null
                    : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/GetStaticFiles/images/{ct.Teacher.User.Photo}"
            }).ToList(),

        }).ToList();
    }


    // Add Course Detail
    public async Task<Result<bool>> CreateCourseDetailAsync(AddCourseDetail request, CancellationToken cancellationToken = default)
    {


        //if (request.School_ClassId != null)
        //{
        //    var checkClassLec = _dbContext.CourseDetails.Any(c => c.CourseId == request.CourseId &&
        //                     c.Lecture == request.Lecture );

        //    if (checkClassLec)
        //        return Result.Failure<bool>(CourseErrors.LectureAlreadyExistsInThisClassError);

        //}
        var checkCourse = await _dbContext.Courses.AnyAsync(i => i.Id == request.CourseId, cancellationToken);
        if (!checkCourse)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        
        
        var checkLectureExists = await _dbContext.CourseDetails
            .AnyAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture , cancellationToken);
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
    public async Task<Result<bool>> UpdateCourseDetailAsync(UpdateCourseDetail request, CancellationToken cancellationToken = default)
    {

        var courseDetail = await _dbContext.CourseDetails.FindAsync(request.Id);
        if (courseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);

        //var CheckCourseDetail = await _dbContext.CourseDetails
        //    .SingleOrDefaultAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture && i.School_ClassId == request.School_ClassId, cancellationToken);
        //if (CheckCourseDetail == null)
        //    return Result.Failure<bool>(CourseErrors.CourseNotFoundError);


        // Update summary file if provided
        if (request.SummaryFile != null && request.SummaryFile.Length > 0)
        {
            // Delete old summary file if exists
            if (!string.IsNullOrEmpty(courseDetail.Summary))
            {
                var SummaryPath = Path.Combine(_filesPath, courseDetail.Summary);
                if (File.Exists(SummaryPath))
                {
                    File.Delete(SummaryPath);
                }
            }
            // save new summary file
            var cvPath = Path.Combine(_filesPath, request.SummaryFile.FileName);
            using var cvStream = File.Create(cvPath);
            await request.SummaryFile.CopyToAsync(cvStream, cancellationToken);
            courseDetail.Summary = request.SummaryFile.FileName;
        }
        // Update video file if provided
        if (request.videoFile != null)
        {
            // Delete old video file if exists
            if (!string.IsNullOrEmpty(courseDetail.Video))
            {
                var VideoPath = Path.Combine(_videosFolder, courseDetail.Video);
                if (File.Exists(VideoPath))
                {
                    File.Delete(VideoPath);
                }
            }
            // save new video file
            var fileExtension = Path.GetExtension(request.videoFile!.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(fileExtension))
                return Result.Failure<bool>(UploadErrors.InvalidFileTypeError);
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_videosFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.videoFile.CopyToAsync(stream);
            }
            courseDetail.Video = fileName;
        }
      
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // upload course carton video
    public async Task<Result<bool>> AddCourseCartonVideoAsync(AddCartoVideo request, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.courseCartoon_Videos
            .SingleOrDefaultAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture , cancellationToken);
        if (CheckCourseDetail != null)
            return Result.Failure<bool>(CourseErrors.CourseWithLectureAlreadyExistsError);
        var course = await _dbContext.Courses
            .SingleOrDefaultAsync(i => i.Id == request.CourseId, cancellationToken);
        if (course == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);

        var newCartoonVideo = new CourseCartoon_video
        {
            CourseId = request.CourseId,
            Lecture = request.Lecture
        };

        // Update video file if provided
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
            newCartoonVideo.Cartoon_video = fileName;
        }
        await _dbContext.courseCartoon_Videos.AddAsync(newCartoonVideo, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // Update course cartoon video
    public async Task<Result<bool>> UpdateCourseCartonVideoAsync(AddCartoVideo request, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.courseCartoon_Videos
            .SingleOrDefaultAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture , cancellationToken);
        if (CheckCourseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseWithLectureAlreadyExistsError);


        // Update video file if provided
        if (request.videoFile != null)
        {
            // Delete old video file if exists
            if (!string.IsNullOrEmpty(CheckCourseDetail.Cartoon_video))
            {
                var VideoPath = Path.Combine(_videosFolder, CheckCourseDetail.Cartoon_video);
                if (File.Exists(VideoPath))
                {
                    File.Delete(VideoPath);
                }
            }
            // save new video file
            var fileExtension = Path.GetExtension(request.videoFile!.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(fileExtension))
                return Result.Failure<bool>(UploadErrors.InvalidFileTypeError);
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_videosFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.videoFile.CopyToAsync(stream);
            }
            CheckCourseDetail.Cartoon_video = fileName;
        }
  
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // delete course cartoon video
    public async Task<Result<bool>> DeleteCourseCartonVideoAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.courseCartoon_Videos
             .SingleOrDefaultAsync(i => i.CourseId == CourseId && i.Lecture == Lec, cancellationToken);
        if (CheckCourseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        // Delete cartoon video if exists 
        if (!string.IsNullOrEmpty(CheckCourseDetail.Cartoon_video))
        {
            var VideoPath = Path.Combine(_videosFolder, CheckCourseDetail.Cartoon_video);
            if (File.Exists(VideoPath))
            {
                File.Delete(VideoPath);
            }
        }
        _dbContext.courseCartoon_Videos.Remove(CheckCourseDetail);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // get course Lectures by courseId and class_id
    public async Task<List<Display_CourseLecture>> GetCourseLecturesAsync(int courseId, CancellationToken cancellationToken = default)
    {
        // Get teacher's course
        //var teacher = await _dbContext.Teachers
        //    .Include(tc => tc.User)
        //    .Include(i => i.TeacherCourses)
        //    //.Include(i => i.teaherAndSchoolClasses)
        //    .AsNoTracking()
        //    .SingleOrDefaultAsync(t => t.teaherAndSchoolClasses.Any(j => j.School_ClassId == classId) &&
        //                               t.TeacherCourses.Any(c => c.CourseId == courseId));
       
        var Course = await _dbContext.TeacherCourses
            .Include(i => i.Teacher).ThenInclude(i => i.User)
            .FirstOrDefaultAsync(i => i.CourseId == courseId , cancellationToken);
           



        var request = httpContextAccessor.HttpContext?.Request;

        var courseDetails = await _dbContext.CourseDetails
            .Include(i => i.Course)
            .AsNoTracking()
            .Where(i => i.CourseId == courseId)
            .Select(i => new Display_CourseLecture
            {
                Id = i.Id,
                CourseId = i.CourseId,
                CourseName = i.Course.Name,
                TeacherName = Course != null ? $"{Course.Teacher.User.FirstName} {Course.Teacher.User.SecondName} {(Course.Teacher.User.ThirdName != null ? Course.Teacher.User.ThirdName : string.Empty)}".Trim() : null,
                Lecture = i.Lecture,
                SummaryFile = i.Summary != null ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{i.Summary}" : null,
 
            })//.DistinctBy(i => i.Lecture)
            .OrderBy(l => l.Lecture)
            .ToListAsync(cancellationToken);
        if (courseDetails.Count == 0)
            return new List<Display_CourseLecture>();

        return courseDetails;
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
            var request = httpContextAccessor.HttpContext?.Request;
            courseDetail.SummaryFile = $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{courseDetail.SummaryFile}";
        }

        return Result.Success(courseDetail);

    }
    // Display all lectures and cartoon videos by courseId
    public async Task<Result<CourseVideosDisplayDto>> GetAllLecturesAndCartoonVideosByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        //  var request = httpContextAccessor.HttpContext?.Request;

        var course = await _dbContext.Courses
            //.Include(c => c.CourseDetails)
            .Include(c => c.courseCartoon_Videos)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);

        if (course == null)
            return Result.Failure<CourseVideosDisplayDto>(CourseErrors.CourseNotFoundError);

        var result = new CourseVideosDisplayDto
        {
            CourseId = course.Id,
            CourseName = course.Name,
            Lectures = course.courseCartoon_Videos.Select(c => c.Lecture).Order().ToList()
        };

        //var lectures = course.CourseDetails
        //    .OrderBy(cd => cd.Lecture)
        //    .Select(cd => new LectureVideoDto
        //    {
        //        Lecture = cd.Lecture,
        //        SummaryFile = !string.IsNullOrEmpty(cd.Summary)
        //            ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{cd.Summary}"
        //            : null,
        //        VideoFile = !string.IsNullOrEmpty(cd.Video)
        //            ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/videos/{cd.Video}"
        //            : null
        //    })
        //    .ToList();

        //var cartoonVideos = course.courseCartoon_Videos
        //    .OrderBy(cv => cv.Lecture)
        //    .Select(cv => new CartoonVideoDto
        //    {
        //        Lecture = cv.Lecture,
        //        VideoFile = !string.IsNullOrEmpty(cv.Cartoon_video)
        //            ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/videos/{cv.Cartoon_video}"
        //            : null
        //    })
        //    .ToList();



        return Result.Success(result);
    }

    // get lec video by courseId and lecture
    public async Task<Result<FileStreamResult>> GetVideoStream(int CourseDetailId, CancellationToken cancellationToken = default)
    {
        var courseDetail = await _dbContext.CourseDetails
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.Id == CourseDetailId ,  cancellationToken);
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
    // get lec video by video name
    public async Task<Result<FileStreamResult>> GetOfflineCourseVideoStream(int CourseDetailId, int studentId , CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include(s => s.StudentCourses)
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == studentId , cancellationToken);
        if (student == null)
            return Result.Failure<FileStreamResult>(StudentErrors.StudentNotFoundError);
        if (student.PlanId != 1)
            return Result.Failure<FileStreamResult>(PlanErrors.PlanNotFoundError);

        var courseDetail = await _dbContext.CourseDetails
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.Id == CourseDetailId, cancellationToken);
        if (courseDetail == null)
            return Result.Failure<FileStreamResult>(CourseErrors.CourseNotFoundError);

        if (student.StudentCourses.Any(sc => sc.CourseId != courseDetail.CourseId))
            return Result.Failure<FileStreamResult>(CourseErrors.StudentNotEnrolledInCourse);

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
    // Get carton vedio by courseId and lecture 
    public async Task<Result<FileStreamResult>> GetCartoonVideoStream(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var courseDetail = await _dbContext.courseCartoon_Videos
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.CourseId == CourseId && i.Lecture == Lec, cancellationToken);
        if (courseDetail == null)
            return Result.Failure<FileStreamResult>(CourseErrors.CourseNotFoundError);
        if (string.IsNullOrEmpty(courseDetail.Cartoon_video))
            return Result.Failure<FileStreamResult>(UploadErrors.FileNotFoundError);
        
        var videoName = courseDetail.Cartoon_video;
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
    public async Task<Result<bool>> DeleteCourseDetailAsync(int CourseDetailId, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.CourseDetails
             .SingleOrDefaultAsync(i => i.Id == CourseDetailId, cancellationToken);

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
    //public async Task<Result<bool>> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default)
    //{
    //    var course = await _dbContext.Courses
    //        .AnyAsync(c => c.Id == courseId, cancellationToken);
    //    if (!course)
    //    {
    //        return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
    //    }
    //    var academicYear = await _dbContext.AcademicYears
    //        .AnyAsync(ay => ay.Id == academicYearId, cancellationToken);
    //    if (!academicYear)
    //    {
    //        return Result.Failure<bool>(AcademicYearErrors.AcademicYearNotFoundError);
    //    }
    //    // Check if the course is already associated with the academic year
    //    var existingAssociation = await _dbContext.AcademicYearCourses
    //        .AnyAsync(ayc => ayc.CourseId == courseId && ayc.AcademicYearId == academicYearId, cancellationToken);
    //    if (existingAssociation)
    //    {
    //        return Result.Failure<bool>(AcademicYearErrors.CourseAlreadyExistsInAcademicYear);
    //    }

    //    var academicYearCourse = new AcademicYearCourse
    //    {
    //        CourseId = courseId,
    //        AcademicYearId = academicYearId
    //    };
    //    await _dbContext.AcademicYearCourses.AddAsync(academicYearCourse, cancellationToken);
    //    await _dbContext.SaveChangesAsync(cancellationToken);
    //    return Result.Success(true);
    //}



    // Get courses price to student enroll in plan online course and Offline plan
    public async Task<Result<List<Display_CourseForPlan>>> GetCoursesDetailsToEnrollAsync(EnrollStudentInPlanCourse request, CancellationToken cancellationToken = default)
    {
       // var returnPrice = new List<Display_CourseForPlan>(); // Initialize the returnPrice object
       if (request.PlanId == 2)
              return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.PlanNotFoundError); // If the plan is offline, return an error
        var student = await _dbContext.Students
            .Include(i => i.StudentCourses)
            .Include(i => i.User)
            .Include(i => i.Parent)
               .ThenInclude(Parent => Parent.Job_Discount)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.parentId && s.User.EmailConfirmed, cancellationToken);
        if (student == null)
            return Result.Failure< List<Display_CourseForPlan> > (StudentErrors.StudentNotFound);
        if (student.StudyLevelId == null)
            return Result.Failure<List<Display_CourseForPlan>>(StudentErrors.StudentStudyLevelNotFoundError);
        if(student.SemesterId == null)
            return Result.Failure<List<Display_CourseForPlan>>(StudentErrors.StudentSemesterNotFoundError);


        var plan = await _dbContext.Plans
            .Include(p => p.Plans_Levels)
            .ThenInclude(pl => pl.StudyLevel)
            .SingleOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken);

        if (plan == null)
            return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.PlanNotFoundError);

        var planLevel = plan.Plans_Levels
           .SingleOrDefault(pl => pl.StudylevelId == student.StudyLevelId);
        if (planLevel == null)
            return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.StudyLevelNotFoundError);

        // returnPrice.OldPrice = price; // Set the old price to the final price of the plan level

        // Check if the student is enrolled in the plan
        //if (student.PlanId != request.PlanId)
        //    return Result.Failure<ReturnPrice>(PlanErrors.StudentNotEnrolledInPlanError);

        // Get the courses for the plan and study level

        var returnPrice = new List<Display_CourseForPlan>(); // Initialize the returnPrice object
        if (request.PlanId == 3)// Online plan courses
        {
            returnPrice = await _dbContext.Courses
           .Include(c => c.StudyLevel)
           .Include(i => i.AcademicYear)
           .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan)
           .Include(i => i.Semester)
           .Where(c => c.CoursesPlans.Any(cp => cp.PlanId == request.PlanId) &&
           c.StudyLevelId == student.StudyLevelId && c.SemesterId == student.SemesterId
            && c.AcademicYear!.IsCurrent == true)
           .Select(i => new Display_CourseForPlan
           {
               Id = i.Id,
               Name = i.Name,
               semesterName = i.Semester!.Name, // Assuming Semester is a navigation property in Course
               Description = i.Description ?? string.Empty,
               OldPrice = i.Price, // Assuming Course has a Price property
               StudyLevel = i.StudyLevel!.Level, // Assuming StudyLevel is a navigation property in Course
               FinalPrice = i.Price - (i.Price * i.DiscountPercentage) // Initialize FinalPrice to OldPrice
           })
           .AsNoTracking()
           .ToListAsync(cancellationToken);
        }
        else if (request.PlanId == 1) // Offline plan
        {
            returnPrice = await _dbContext.Courses
           .Include(c => c.StudyLevel)
           .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan
           .Include(i => i.Semester)
           .Where(c => c.CoursesPlans.Any(cp => cp.PlanId == request.PlanId) &&
           c.StudyLevelId == student.StudyLevelId && c.SemesterId == student.SemesterId
              )
           .Select(i => new Display_CourseForPlan
           {
               Id = i.Id,
               Name = i.Name,
               semesterName = i.Semester!.Name, // Assuming Semester is a navigation property in Course
               Description = i.Description ?? string.Empty,
               OldPrice = i.Price, // Assuming Course has a Price property
               StudyLevel = i.StudyLevel!.Level, // Assuming StudyLevel is a navigation property in Course
               FinalPrice = i.Price - (i.Price * i.DiscountPercentage) // Initialize FinalPrice to OldPrice
           })
           .AsNoTracking()
           .ToListAsync(cancellationToken);
        }
        else
        {
            return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.PlanNotFoundError);
        }

        // check if the student is already enrolled in the courses
        if (student.StudentCourses.Any())
        {
            foreach (var course in returnPrice)
            {
                // Remove courses that the student is already enrolled in
                if (student.StudentCourses.Any(sc => sc.CourseId == course.Id))
                {
                    returnPrice.Remove(course);
                }
            }
        }



        // check if parent have job discount

        //var parent = await _dbContext.Parents
        //    .Include(p => p.Job_Discount)
        //    .SingleOrDefaultAsync(p => p.Id == request.parentId, cancellationToken);

        var parent = student.Parent; // Assuming Parent is a navigation property in Student

        if (parent == null)
            return Result.Failure<List<Display_CourseForPlan>>(ParentErrors.ParentNotFoundError);

        // Check if a discount code is provided
        if (!string.IsNullOrEmpty(request.DiscountCode))
        {
            var discountCode = await _dbContext.discount_Codes
                .SingleOrDefaultAsync(dc => dc.Code == request.DiscountCode && dc.IsActive, cancellationToken);
            if (discountCode == null)
                return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.InvalidJobDiscountError);

            if (discountCode.ExpirationDate < DateTime.Now)
            {
                // DisActivate the discount code if it has expired
                discountCode.IsActive = false;
                _dbContext.discount_Codes.Update(discountCode);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.InvalidJobDiscountError);
            }

            if (discountCode.Max_Uses.HasValue && discountCode.Current_Uses >= discountCode.Max_Uses)
            {
                // DisActivate the discount code if it has expired
                discountCode.IsActive = false;
                _dbContext.discount_Codes.Update(discountCode);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.DiscountCodeMaxUsesReachedError);
            }
            discountCode.Current_Uses += 1; // Increment the usage count
            _dbContext.discount_Codes.Update(discountCode);
            await _dbContext.SaveChangesAsync(cancellationToken);


            // Apply the discount code to the price of each course
            foreach (var course in returnPrice)
            {
                var discountAmount = course.OldPrice * discountCode.Discount;
                course.FinalPrice = course.FinalPrice - discountAmount; // Set the final price after discount
            }
            return Result.Success(returnPrice);

        }


        // If the parent has a job discount, apply it to the price
        if (parent.IsJobDiscountAccepted && parent.Job_Discount != null)
        {
            var discount = parent.Job_Discount.Discount;
            if (discount <= 0 || discount > 1)
                return Result.Failure<List<Display_CourseForPlan>>(PlanErrors.InvalidJobDiscountError);
            // Calculate the discounted price
            foreach (var course in returnPrice)
            {
                var discountedPrice = course.FinalPrice - ( course.OldPrice * discount );
                course.FinalPrice = discountedPrice; // Set the final price after discount
            }
            
            return Result.Success(returnPrice);
        }

        // Assuming the Plan has a Price property
        return Result.Success(returnPrice);
    }



    // Get courses to student enroll in online plan courses or offline plan 
    public async Task<List<Display_Course>> GetCoursesNameToEnrollAsync(int studentId , int planId, CancellationToken cancellationToken = default)
    {
        if (planId != 1 && planId != 3)
        {
            return new List<Display_Course>();
        }
        var student = await _dbContext.Students
            .Include(s => s.User)
            .Include(i => i.StudentCourses)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.User.EmailConfirmed , cancellationToken);
        if (student == null )
        {
            return new List<Display_Course>();
        }
        
        // Get courses that match the student's plan and study level or offline plan
        var courses = await _dbContext.Courses
            .Include(i => i.AcademicYear)
            .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan)
            .Where(c => c.CoursesPlans.Any(cp => cp.PlanId == planId) && c.StudyLevelId == student.StudyLevelId
            && c.SemesterId == student.SemesterId && c.AcademicYear!.IsCurrent == true )
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (student.StudentCourses.Any())
        {   
            foreach (var course in courses)
            {

                // Remove courses that the student is already enrolled in
                if (student.StudentCourses.Any(sc => sc.CourseId == course.Id))
                {
                    courses.Remove(course);
                }
            }
        }


        return courses.Select(c => new Display_Course
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();
    }
    // Enroll student in course after payment in onlin plan only
    public async Task<Result<bool>> EnrollStudentInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include (s => s.User)
            .Include(s => s.StudentCourses)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.User.EmailConfirmed, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        //if (student.IsPayed == false)
        //{
        //    return Result.Failure<bool>(StudentErrors.StudentNotpayed);
        //}
        if (student.PlanId != 2)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInOnlinePlan);
        }
        // Check if the student is already enrolled in the course
        if (student.StudentCourses.Any(sc => sc.CourseId == courseId))
        {
            return Result.Failure<bool>(CourseErrors.StudentAlreadyEnrolledInCourse);
        }

        var course = await _dbContext.Courses
            .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan)
            .Include(i => i.AcademicYear)
            .FirstOrDefaultAsync(c => c.Id == courseId && c.AcademicYear!.IsCurrent == true, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        if (course.CoursesPlans.Any(cp => cp.PlanId != student.PlanId) )
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentPlan);
        }
        if (course.StudyLevelId == student.StudyLevelId)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentStudyLevel);
        }

        var studentCourse = new StudentCourse
        {
            StudentId = studentId,
            CourseId = courseId
        };
        await _dbContext.StudentCourses.AddAsync(studentCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }


    // display courses for a student now by studentId
    public async Task<List<Display_CourseForStudent>> StudentCoursesNowAsync(int studentId, CancellationToken cancellationToken = default)
    {
        //var student = await _dbContext.Students
        //    .Include(s => s.StudentCourses).ThenInclude(sc => sc.Course).ThenInclude(s => s.StudyLevel)
        //    .Include(s => s.StudentCourses).ThenInclude(sc => sc.Course).ThenInclude(s => s.Semester)
        //    .FirstOrDefaultAsync(s => s.Id == studentId , cancellationToken);
        var student = await _dbContext.Students
            .Include(s => s.StudentCourses)
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
            return new List<Display_CourseForStudent>();

        if (student.IsPayed != true)
            return new List<Display_CourseForStudent>();

        var studentCourses = await _dbContext.StudentCourses
            .Include(i => i.Course)
            .ThenInclude(c => c.StudyLevel)
            .Include(i => i.Course.Semester)
            .Include(i => i.Teacher)
              .ThenInclude(i => i.User)
            .AsNoTracking()
            .Where(sc => sc.StudentId == studentId 
            && sc.Student.StudyLevelId == sc.Course.StudyLevelId && sc.IsPayed == true )
            .Select(s => new Display_CourseForStudent
            {
                Id = s.CourseId,
                Name = s.Course.Name,
                StudyLevel = s.Course.StudyLevel!.Level, // Assuming StudyLevel is a navigation property in Course
                semsterName = s.Course.Semester!.Name, // Assuming Semester is a navigation property in Course
                TeacherId = s.TeacherId ?? null,
                TeacherName = s.Teacher == null ? null :  $"{s.Teacher.User.FirstName} {s.Teacher.User.SecondName} {(s.Teacher.User.ThirdName ?? string.Empty)}".Trim(),
            }).ToListAsync(cancellationToken);
        if (studentCourses == null)
        {
            return new List<Display_CourseForStudent>();
        }
        return studentCourses;
    }


    // Enroll student in course onlin courses plan only
    public async Task<Result<bool>> EnrollStudentInCourseOnlineAsync(EnrollStudentInCourse request , CancellationToken cancellationToken = default)
    {

        if (request.PlanId != 3)
            return Result.Failure<bool>(PlanErrors.PlanMustBeOnlineCourseNotAnotherTypeError);

        var student = await _dbContext.Students
            .Include(s => s.User)
            .Include(s => s.StudentCourses)
            .FirstOrDefaultAsync(s => s.Id == request.studentId && s.User.EmailConfirmed, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        if (student.StudentCourses.Any(c => c.CourseId == request.courseId))
        {
            return Result.Failure<bool>(CourseErrors.StudentAlreadyEnrolledInCourse);
        }
       
        
        var course = await _dbContext.Courses
            .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan)`
            .Include(i => i.AcademicYear)
            .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == request.courseId && c.AcademicYear!.IsCurrent == true, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        if (course.CoursesPlans.Any( c => c.PlanId != student.PlanId) )
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentPlan);
        }
        if (course.StudyLevelId != student.StudyLevelId)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentStudyLevel);
        }


        
        student.PlanId = 3;
        student.IsPayed = true; // Assuming the student has paid for the course

        var studentCourse = new StudentCourse
        {
            StudentId = request.studentId,
            CourseId = request.courseId,
            IsPayed = true , // Assuming the student has paid for the cours
        };
        await _dbContext.StudentCourses.AddAsync(studentCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // Get all courses for a student Enrolled it  by studentId
    public async Task<StudentInfoDto> GetAllCoursestByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.Semester)
                        .ThenInclude(s => s.Courses)
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.StudyLevel)
            .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                    .ThenInclude(c => c.AcademicYear)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        if (student == null)
        {
            return null; // or throw an exception
        }

        //var studyLevels = student.StudentCourses
        //    .Select(sc => new StudyLevelDto
        //    {
        //       // Id = sc.Course.StudyLevel.Id,
        //        Level = sc.Course.StudyLevel.Level,
        //        Semesters = new List<SemesterDto>
        //        {
        //            new SemesterDto
        //            {
        //                Id = sc.Course.Semester!.Id,
        //                Name = sc.Course.Semester.Name,
        //                Courses = new List<CourseDto>
        //                {
        //                    new CourseDto
        //                    {
        //                      //  Id = sc.Course.Id,
        //                        Name = sc.Course.Name,
        //                        Year = $"{sc.Course.AcademicYear!.StartDate.Year} - {sc.Course.AcademicYear!.EndDate.Year}" // Assuming AcademicYear is a navigation property in Course

        //                    }
        //                }
        //            }
        //        }.OrderBy(s => s.Id).ToList()
        //    }).OrderBy(p => p.Level).Distinct().ToList();

        var studyLevels = student.StudentCourses
          .GroupBy(sc => sc.Course.StudyLevel)
          .Select(levelGroup => new StudyLevelDto
          {
              Level = levelGroup.Key.Level,
              Semesters = levelGroup
                  .GroupBy(sc => sc.Course.Semester)
                  .Select(semesterGroup => new SemesterDto
                  {
                      Id = semesterGroup.Key.Id,
                      Name = semesterGroup.Key.Name,
                      Courses = semesterGroup
                          .Select(sc => new CourseDto
                          {
                              Name = sc.Course.Name,
                              Year = $"{sc.Course.AcademicYear.StartDate.Year} - {sc.Course.AcademicYear.EndDate.Year}"
                          })
                          .Distinct()
                          .OrderBy(c => c.Name)
                          .ToList()
                  })
                  .OrderBy(s => s.Id)
                  .ToList()
          })
          .OrderBy(l => l.Level).ToList();
          

        return new StudentInfoDto
        {
           // StudentId = studentId,
            StudyLevels = studyLevels
        };
    }

    // display courses teacher teach by courseId in offline plan only
    public async Task<List<Display_CourseForTeacher>> GetCoursesByTeacherIdAsync(int courseid, CancellationToken cancellationToken = default)
    {
        var request = httpContextAccessor.HttpContext?.Request;
        var teacher = await _dbContext.Teachers
            .Include(t => t.TeacherCourses)
            .Include(i => i.User)
            .AsNoTracking()
            .Where(t => t.TeacherCourses.Any(i => i.CourseId == courseid))
            .Select(s => new Display_CourseForTeacher
            {
                teacherId = s.Id,
                TeacherName = $"{s.User.FirstName} {s.User.SecondName} {(s.User.ThirdName ?? string.Empty)}".Trim(),
                photo = string.IsNullOrEmpty(s.User.Photo) ? null
                : $"{request.Scheme}://{request.Host}/GetStaticFiles/images/{s.User.Photo}"
            }).ToListAsync(cancellationToken);
        if (teacher == null || !teacher.Any())
        {
            return new List<Display_CourseForTeacher>();
        }

        return teacher;

    }
    // Enrol student in course by teacherId and courseId in offline plan only
    public async Task<Result<bool>> EnrollStudentInCourseOfflineAsync(EnrollStudentInCourseOffline request, CancellationToken cancellationToken = default)
    {

        if (request.PlanId != 1)
            return Result.Failure<bool>(PlanErrors.PlanMustBeOfflineNotAnotherTypeError);

        var student = await _dbContext.Students
            .Include(s => s.User)
            .Include(s => s.StudentCourses)
            .FirstOrDefaultAsync(s => s.Id == request.studentId && s.User.EmailConfirmed, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        if (student.StudentCourses.Any(c => c.CourseId == request.courseId))
        {
            return Result.Failure<bool>(CourseErrors.StudentAlreadyEnrolledInCourse);
        }

        var course = await _dbContext.Courses
            .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan)
         .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == request.courseId , cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        if (course.CoursesPlans.Any(c => c.PlanId != student.PlanId))
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentPlan);
        }
        if (course.StudyLevelId != student.StudyLevelId)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentStudyLevel);
        }

        student.PlanId = request.PlanId;
        student.IsPayed = true; // Assuming the student has paid for the course

        var studentCourse = new StudentCourse
        {
            StudentId = request.studentId,
            CourseId = request.courseId,
            IsPayed = true , // Assuming the student has paid for the course
            TeacherId = request.teacherId, // Assuming you have a TeacherId in the request
        };
        await _dbContext.StudentCourses.AddAsync(studentCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // get course Lectures by courseId for offline plan only
    public async Task<Display_OfflineCourseLecture> GetCourseOfflineLecturesAsync(int courseId , int teacherId , CancellationToken cancellationToken = default)
    {
        var request = httpContextAccessor.HttpContext?.Request;

        var courseDetails = await _dbContext.TeacherCourses
            .Include(i => i.Course)
              .ThenInclude(c => c.CourseDetails)
            .Include(i => i.Teacher)
              .ThenInclude(t => t.User)
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.CourseId == courseId && i.TeacherId == teacherId, cancellationToken);
        if (courseDetails == null)
            return new Display_OfflineCourseLecture();

        //var teacherClass = await _dbContext.Teachers
        //    .Include(t => t.teaherAndSchoolClasses)
        //    .AsNoTracking()
        //    .SingleOrDefaultAsync(t => t.Id == teacherId && t.teaherAndSchoolClasses.Any(c => c.School_ClassId == courseDetails.Course.ClassId), cancellationToken);

        //if (teacherClass == null)
        //    return new Display_OfflineCourseLecture();

        var result = new Display_OfflineCourseLecture();
        result.CourseId = courseDetails.CourseId;
        result.CourseName = courseDetails.Course.Name;
        result.TeacherName = $"{courseDetails.Teacher.User.FirstName} {courseDetails.Teacher.User.SecondName} {(courseDetails.Teacher.User.ThirdName != null ? courseDetails.Teacher.User.ThirdName : string.Empty)}".Trim();
        result.Lectures = courseDetails.Course.CourseDetails.Select(cd => new Display_CourseLectureDetail
        {
            Id = cd.Id,
            Lecture = cd.Lecture,
            SummaryFile = cd.Summary != null ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{cd.Summary}" : null,

        }).DistinctBy(i => i.Lecture).OrderBy(l => l.Lecture).ToList();

        return result;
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
