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

        var checkCourse = await _dbContext.Courses.AnyAsync(i => i.Id == request.CourseId, cancellationToken);
        if (!checkCourse)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        var checkLectureExists = await _dbContext.CourseDetails
            .AnyAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture && i.School_ClassId == request.School_ClassId, cancellationToken);
        if (checkLectureExists)
            return Result.Failure<bool>(CourseErrors.LectureAlreadyExistsError);

        var newCourseDetail = new CourseDetail();
        newCourseDetail.CourseId = request.CourseId;
        newCourseDetail.Lecture = request.Lecture;
        newCourseDetail.School_ClassId = request.School_ClassId;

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
            .SingleOrDefaultAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture && i.School_ClassId == request.School_ClassId, cancellationToken);
        if (CheckCourseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);

        var course = await _dbContext.Courses
            .AnyAsync(i => i.Id == request.CourseId, cancellationToken);
        if (!course)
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
            // save new summary file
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
            CheckCourseDetail.Video = fileName;
        }
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }
    // upload course carton video
    public async Task<Result<bool>> AddCourseCartonVideoAsync(AddCartoVideo request, CancellationToken cancellationToken = default)
    {
        var CheckCourseDetail = await _dbContext.courseCartoon_Videos
            .SingleOrDefaultAsync(i => i.CourseId == request.CourseId && i.Lecture == request.Lecture , cancellationToken);
        if (CheckCourseDetail == null)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        var course = await _dbContext.Courses
            .AnyAsync(i => i.Id == request.CourseId, cancellationToken);
        if (!course)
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
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);

        var course = await _dbContext.Courses
               .AnyAsync(i => i.Id == request.CourseId, cancellationToken);
        if (!course)
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);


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
    public async Task<List<Display_CourseLecture>> GetCourseLecersAsync(int courseId, int classId, CancellationToken cancellationToken = default)
    {
        // Get teacher's course
        var teacher = await _dbContext.Teachers
            .Include(tc => tc.User)
            .Include(i => i.TeacherCourses)
            .Include(i => i.teaherAndSchoolClasses).AsNoTracking()
            .SingleOrDefaultAsync(t => t.teaherAndSchoolClasses.Any(j => j.School_ClassId == classId) &&
                                       t.TeacherCourses.Any(c => c.CourseId == courseId));

        var request = _httpContextAccessor.HttpContext?.Request;

        var courseDetails = await _dbContext.CourseDetails
            .AsNoTracking()
            .Where(i => i.CourseId == courseId && i.School_ClassId == classId)
            .Select(i => new Display_CourseLecture
            {
                CourseName = i.Course.Name,
                Lecture = i.Lecture,
                CourseId = i.CourseId,
                SummaryFile = i.Summary != null ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{i.Summary}" : null,
                TeacherName = teacher != null ? $"{teacher.User.FirstName} {teacher.User.SecondName} {(teacher.User.ThirdName != null ? teacher.User.ThirdName : string.Empty)}".Trim() : "No Teacher Assigned"
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        if (courseDetails.Count == 0)
            return new List<Display_CourseLecture>();
        // Add base URL to SummaryFile if it exists
       
        //foreach (var detail in courseDetails)
        //{
        //    if (detail.SummaryFile != null)
        //    {
        //        detail.SummaryFile = $"{request!.Scheme}://{request.Host}/GetStaticFiles/files/{detail.SummaryFile}";
        //    }
        //}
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



    // Get courses price to student enroll in plan online course
    public async Task<Result<List<Display_CourseForPlan>>> GetCoursesDetailsToEnrollAsync(EnrollStudentInPlanCourse request, CancellationToken cancellationToken = default)
    {
       // var returnPrice = new List<Display_CourseForPlan>(); // Initialize the returnPrice object

        var student = await _dbContext.Students
            .Include(i => i.User)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.parentId, cancellationToken);
        if (student == null)
            return Result.Failure< List<Display_CourseForPlan> > (StudentErrors.StudentNotFound);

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
        var returnPrice = await _dbContext.Courses
            .Include(c => c.StudyLevel)
            .Where(c => c.PlanId == request.PlanId && c.StudyLevelId == student.StudyLevelId && c.SemesterId == request.semesterId)
            .Select(i => new Display_CourseForPlan
            {
                Id = i.Id,
                Name = i.Name,
                Description = i.Description ?? string.Empty,
                OldPrice = i.Price  , // Assuming Course has a Price property
                StudyLevel = i.StudyLevel!.Level, // Assuming StudyLevel is a navigation property in Course
                FinalPrice = i.Price - (i.Price * i.DiscountPercentage ) // Initialize FinalPrice to OldPrice
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);


        // check if parent have job discount
        var parent = await _dbContext.Parents
            .Include(p => p.Job_Discount)
            .SingleOrDefaultAsync(p => p.Id == request.parentId, cancellationToken);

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



    // Get courses to student enroll in
    public async Task<List<Display_Course>> GetCoursesNameToEnrollAsync(int studentId ,int semesterId , CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return new List<Display_Course>();
        }
        // Get courses that match the student's plan and study level
        var courses = await _dbContext.Courses
            .Where(c => c.PlanId == student.PlanId && c.StudyLevelId == student.StudyLevelId && c.SemesterId == semesterId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return courses.Select(c => new Display_Course
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();
    }

    // display courses for a student now by studentId
    public async Task<List<Display_CourseForStudent>> StudentCoursesNowAsync(int studentId, CancellationToken cancellationToken = default)
    {
        //var student = await _dbContext.Students
        //    .Include(s => s.StudentCourses).ThenInclude(sc => sc.Course).ThenInclude(s => s.StudyLevel)
        //    .Include(s => s.StudentCourses).ThenInclude(sc => sc.Course).ThenInclude(s => s.Semester)
        //    .FirstOrDefaultAsync(s => s.Id == studentId , cancellationToken);

        var student = await _dbContext.StudentCourses
            .Include(i => i.Course)
            .ThenInclude(c => c.StudyLevel)
            .Include(i => i.Course.Semester)
            .Include(i => i.Student)
            .Where(sc => sc.StudentId == studentId && sc.Student.StudyLevelId == sc.Course.StudyLevelId)
            .AsNoTracking().ToListAsync(cancellationToken);

        if (student == null)
        {
            return new List<Display_CourseForStudent>();
        }
        return student.Select(sc => new Display_CourseForStudent
        {
            Id = sc.CourseId,
            Name = sc.Course.Name,
            StudyLevel = sc.Course.StudyLevel!.Level, // Assuming StudyLevel is a navigation property in Course
            semsterName = sc.Course.Semester!.Name, // Assuming Semester is a navigation property in Course
           
        }).ToList();
    }
    // Enroll student in course after payment in onlin plan only
    public async Task<Result<bool>> EnrollStudentInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        var student = await _dbContext.Students
            .Include(s => s.StudentCourses)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        //if (student.IsPayed == false)
        //{
        //    return Result.Failure<bool>(StudentErrors.StudentNotpayed);
        //}
        if (student.PlanId == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInOnlinePlan);
        }
        // Check if the student is already enrolled in the course
        if (student.StudentCourses.Any(sc => sc.CourseId == courseId))
        {
            return Result.Failure<bool>(CourseErrors.StudentAlreadyEnrolledInCourse);
        }

        var course = await _dbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        if (course.PlanId != student.PlanId)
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


    // Enroll student in course onlin courses plan only
    public async Task<Result<bool>> EnrollStudentInCourseOnlineAsync(EnrollStudentInCourse request , CancellationToken cancellationToken = default)
    {

        if (request.PlanId != 3)
            return Result.Failure<bool>(PlanErrors.PlanMustBeOnlineCourseNotAnotherTypeError);

        var student = await _dbContext.Students
            .Include(s => s.StudentCourses)
            .FirstOrDefaultAsync(s => s.Id == request.studentId, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(StudentErrors.StudentNotFoundError);
        }
        // check if payed the course price or not
        var ispayed = student.StudentCourses.SingleOrDefault(c => c.CourseId == request.courseId);
        //if (!student.IsPayed)
         //    return Result.Failure<bool>(CourseErrors.StudentNotPayed);

        //if (!ispayed!.IsPayed)
        //    return Result.Failure<bool>(CourseErrors.StudentNotPayed);
       
        //if (student.PlanId == null)
        //{
        //    return Result.Failure<bool>(StudentErrors.StudentNotEnrolledInOnlinePlan);
        //}
        // Check if the student is already enrolled in the course
        if (ispayed != null)
        {
            return Result.Failure<bool>(CourseErrors.StudentAlreadyEnrolledInCourse);
        }

        if (student.PlanId == null)
            student.PlanId = request.PlanId;
        student.StudentCourses.SingleOrDefault(i=> i.CourseId == request.courseId)!.IsPayed = true;

        var course = await _dbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == request.courseId, cancellationToken);
        if (course == null)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotFoundError);
        }
        if (course.PlanId != student.PlanId)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentPlan);
        }
        if (course.StudyLevelId != student.StudyLevelId)
        {
            return Result.Failure<bool>(CourseErrors.CourseNotInStudentStudyLevel);
        }


        var studentCourse = new StudentCourse
        {
            StudentId = request.studentId,
            CourseId = request.courseId
        };
        await _dbContext.StudentCourses.AddAsync(studentCourse, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // Get all courses for a student by studentId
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
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        if (student == null)
        {
            return null; // or throw an exception
        }

        var studyLevels = student.StudentCourses
            .Select(sc => new StudyLevelDto
            {
                Id = sc.Course.StudyLevel.Id,
                Level = sc.Course.StudyLevel.Level,
                Semesters = new List<SemesterDto>
                {
                    new SemesterDto
                    {
                        Id = sc.Course.Semester!.Id,
                        Name = sc.Course.Semester.Name,
                        Courses = new List<CourseDto>
                        {
                            new CourseDto
                            {
                                Id = sc.Course.Id,
                                Name = sc.Course.Name
                            }
                        }
                    }
                }.OrderBy(s => s.Id).ToList()
            }).Distinct().ToList();

        return new StudentInfoDto
        {
            StudentId = studentId,
            StudyLevels = studyLevels
        };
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
