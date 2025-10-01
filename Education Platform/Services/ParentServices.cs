using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.User;
using Education_Platform.Errors;
using Education_Platform.Models;
using Education_Platform.Services.IServices;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Education_Platform.Services;

public class ParentServices(
    ApplicationDbContext applicationDbContext,
    UserManager<User> userManager,
    IWebHostEnvironment webHostEnvironment,
       IEmailService emailService ,
         IHttpContextAccessor httpContextAccessor,
    ILogger<ParentServices> logger) : IParentServices
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;
    private readonly UserManager<User> _userManager = userManager;
    private readonly IEmailService emailService = emailService;
    private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;
    private readonly ILogger<ParentServices> _logger = logger;
   // private readonly string _imagesPath = $"{webHostEnvironment.WebRootPath}/images";
    private readonly string _filesPath = $"{webHostEnvironment.WebRootPath}/files";


    public async Task<Result<bool>> CreateParentAsync(CreateParent request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        // Check if email already exists
        var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (emailExists)
        {
            return Result.Failure<bool>(UserErrors.EmailUnque);
        }

        // Check if SSN already exists
        //var ssnExists = await _dbContext.Users.AnyAsync(u => u.SSN == request.SSN, cancellationToken);
        //if (ssnExists)
        //{
        //    return Result.Failure<CreateParent>(ParentErrors.SSNUniqueError);
        //}

        // Create User
        var user = request.Adapt<User>();
        user.UserName = request.Email;
        user.EmailConfirmed = true;

        var createUserResult = await _userManager.CreateAsync(user, request.Password);
        if (!createUserResult.Succeeded)
        {
            _logger.LogError("User creation failed: {Errors}", string.Join(", ", createUserResult.Errors.Select(e => e.Description)));
            return Result.Failure<bool>(UserErrors.NotSavedError);
        }

        // Add Roles to user
        await _userManager.AddToRoleAsync(user, DefaultRoles.Parent);

        // Create Parent
        var parent = request.Adapt<Parent>();
        parent.UserId = user.Id;


        // Add phones if any
        if (request.AllPhones != null && request.AllPhones.Any())
        {
            parent.Phones = request.AllPhones.Select(p => new ParentPhone
            {
                Phone = p,
                ParentId = parent.Id
            }).ToList();
        }

        // Add jobs if any
        if (request.Jobs != null && request.Jobs.Any())
        {
            parent.Jobs = request.Jobs.Select(j => new ParentJob
            {
                Job = j.Job,
                Gender = j.Gender,
                ParentId = parent.Id
            }).ToList();
        }


        // sending email to user

        var emailContent = $@"
            Dear {user.FirstName},

            We’re delighted to welcome you and your child to [Education Platform], our safe and engaging learning platform designed for preschool and primary school students.

            Why Choose Us?
            ✅ Personalized Learning: Fun, age-appropriate lessons for Kindergarten & Primary levels
            ✅ Interactive Activities: Games, videos, and quizzes that make learning exciting
            ✅ Parent Dashboard: Track your child’s progress in real-time
            ✅ Safe & Secure: A child-friendly digital environment

            How to Get Started:
            1️⃣ Log in to your parent account
            2️⃣ Explore our Preschool (KG) or Primary learning paths
            3️⃣ Let your child discover joyful learning!

            We’re here to support your child’s educational journey every step of the way.

            Best regards,
            Edu-Smart.Ai Team

            ---------------------------------------------------------

            عزيزي {user.FirstName}،

            يسعدنا أن نرحب بك وبطفلك في [منصة التعليم]، منصتنا الآمنة والممتعة المصممة لطلاب رياض الأطفال والمرحلة الابتدائية.

            لماذا تختارنا؟
            ✅ تعليم شخصي: دروس ممتعة ومناسبة لعمر طفلك لمرحلة رياض الأطفال والابتدائية  
            ✅ أنشطة تفاعلية: ألعاب، فيديوهات، واختبارات تجعل التعلم ممتعًا  
            ✅ لوحة متابعة للوالدين: لمتابعة تقدم طفلك لحظة بلحظة  
            ✅ بيئة آمنة: منصة رقمية مناسبة للأطفال  

            كيف تبدأ؟
            1️⃣ قم بتسجيل الدخول إلى حساب ولي الأمر  
            2️⃣ استكشف مسارات التعلم لرياض الأطفال أو المرحلة الابتدائية  
            3️⃣ دع طفلك يكتشف متعة التعلم!  

            نحن هنا لدعم رحلة طفلك التعليمية في كل خطوة.

            مع أطيب التحيات،  
            فريق Edu-Smart.Ai
            ";

        var Subject = "🌟 Welcome | مرحبًا بك في Edu-Smart.Ai – Where Young Minds Shine!";
        BackgroundJob.Enqueue(() => emailService.SendEmailAsync(user.Email, Subject, emailContent));

        //var emailContent = $"Dear {user.FirstName},\r\n\r\nWe’re delighted to welcome you and your child to [Education Platform], our safe and engaging learning platform designed for preschool and primary school students.\r\n\r\nWhy Choose Us?\r\n✅ Personalized Learning: Fun, age-appropriate lessons for Kindergarten & Primary levels\r\n✅ Interactive Activities: Games, videos, and quizzes that make learning exciting\r\n✅ Parent Dashboard: Track your child’s progress in real-time\r\n✅ Safe & Secure: A child-friendly digital environment\r\n\r\nHow to Get Started:\r\n1️⃣ Log in to your parent account\r\n2️⃣ Explore our Preschool (KG) or Primary learning paths\r\n3️⃣ Let your child discover joyful learning!\r\n\r\n\r\n\r\nWe’re here to support your child’s educational journey every step of the way.\r\n\r\nBest regards, .";
        //var Subject = "🌟 Welcome to Edu-Smart.Ai – Where Young Minds Shine!";
        //BackgroundJob.Enqueue(() => emailService.SendEmailAsync(user.Email, Subject, emailContent));

        await _dbContext.Parents.AddAsync(parent, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true); 
    }
    // display parent info

    public async Task<Result<ParentInfo>> GetParentInfoAsync(string userId, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .Include(p => p.Phones)
            .Include(p => p.Jobs)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        var result = new ParentInfo
        {
            FirstName = parent.User.FirstName,
            SecondName = parent.User.SecondName,
            ThirdName = parent.User.ThirdName ?? null,
            //Country = parent.User.Country,
            //Governorate = parent.User.Governorate,
            Email = parent.User.Email,
            Password = parent.User.Password,
            WhatsApp_number = parent.WhatsApp_number,
            Jobs = parent.Jobs.Select(i => new ParentJobDto
            {
                Job = i.Job,
                Gender = i.Gender
            }).ToList(),
            AllPhones = parent.Phones.Select(i => i.Phone).ToList()
        };

        return Result.Success(result);
    }






    public async Task<Result<bool>> UpdateParentAsync(UpdateParent request, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .Include(p => p.Phones)
            .Include(p => p.Jobs)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (parent == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        // Check if email is being changed and if new email already exists
        if (parent.User!.Email != request.Email)    
        {
            var emailExists = await _dbContext.Users
                .AnyAsync(u => u.Email == request.Email && u.Id != parent.UserId, cancellationToken);
            if (emailExists)
            {
                return Result.Failure<bool>(UserErrors.EmailUnque);
            }
        }


        // Update password if provided
        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(parent.User);
            var result = await _userManager.ResetPasswordAsync(parent.User, token, request.Password);
            if (!result.Succeeded)
            {
                _logger.LogError("Password reset failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return Result.Failure<bool>(UserErrors.PasswordUpdateFailed);
            }
            parent.User.Password = request.Password;

        }

        // Update parent properties
        parent = request.Adapt(parent);
        //parent.User!.Email = request.Email;
        //parent.User.UserName = request.Email;

        //parent.User = request.Adapt(parent.User);
        parent.User.Email = request.Email;
        parent.User.UserName = request.Email;
        parent.User.FirstName = request.FirstName;
        parent.User.SecondName = request.SecondName;
        parent.User.ThirdName = request.ThirdName ?? null ;
        //parent.User.Country = request.Country;
        //parent.User.Governorate = request.Governorate;


        // Update phones
        if (request.AllPhones != null)
        {
            // Remove existing phones not in the request
            var phonesToRemove = parent.Phones!
                .Where(p => !request.AllPhones.Any(rp => rp == p.Phone))
                .ToList();

            foreach (var phone in phonesToRemove)
            {
                parent.Phones.Remove(phone);
            }

            // Add new phones
            foreach (var phone in request.AllPhones)
            {
                if (!parent.Phones.Any(p => p.Phone == phone))
                {
                    parent.Phones.Add(new ParentPhone
                    {
                        Phone = phone,
                        ParentId = parent.Id
                    });
                }
            }
        }

        // Update jobs
        if (request.Jobs != null)
        {
            // Remove existing jobs not in the request
            var jobsToRemove = parent.Jobs
                .Where(j => !request.Jobs.Any(rj => rj.Job == j.Job))
                .ToList();

            foreach (var job in jobsToRemove)
            {
                parent.Jobs.Remove(job);
            }

            // Add new jobs
            foreach (var job in request.Jobs)
            {
                var existingJob = parent.Jobs.FirstOrDefault(j => j.Job == job.Job);
                if (existingJob != null)
                {
                    existingJob.Gender = job.Gender;
                }
                else
                {
                    parent.Jobs.Add(new ParentJob
                    {
                        Job = job.Job,
                        Gender = job.Gender,
                        ParentId = parent.Id
                    });
                }
            }
        }

      
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
    

    }

    public async Task<Result<bool>> DeleteParentAsync(int id, CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (parent == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }
    
        
            // Delete parent first to avoid reference issues
            _dbContext.Parents.Remove(parent);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Then delete user
            if (parent.User != null)
            {
                var result = await _userManager.DeleteAsync(parent.User);
                if (!result.Succeeded)
                {
                    _logger.LogError("User deletion failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    return Result.Failure<bool>(UserErrors.UserDeleteError);
                }
            }

            return Result.Success(true);
        
     
    }

   
    // Add Parent profile 
    public async Task<Result<ParentProfile>> ParentProfileAsync(int parentId, CancellationToken cancellationToken = default)
    {

        var parent = await _dbContext.Parents
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Jobs)
            .Include(p => p.Phones)
           // .Include(p => p.Job_Discount)
            .SingleOrDefaultAsync(p => p.Id == parentId, cancellationToken);
        if (parent == null)
        {
            return Result.Failure<ParentProfile>(UserErrors.UserNotFoundError);
        }
        // get student info by parentId
        var Children = await _dbContext.Students
            .AsNoTracking()
             .Include(s => s.User)
            .Include(s => s.Stage)
            .Include(s => s.Plan)
            .Include(s => s.StudyLevel)
            .Where(s => s.ParentId == parent.Id && s.User.EmailConfirmed ).ToListAsync(cancellationToken);
        // Create ParentProfile object
        var result = new ParentProfile();

        // from user 
        result.FullName = $"{parent.User!.FirstName} {parent.User.SecondName} {(parent.User.ThirdName != null ? parent.User.ThirdName : string.Empty)}".Trim();
        result = parent.User.Adapt(result);
        result.WhatsApp_number = parent.WhatsApp_number;
        // jobs
        result.Jobs = parent.Jobs!.Select(i => new ParentJobProfile
        {
            Job = i.Job,
            Gender = i.Gender
        }).ToList();

        // Phones
        result.Phones = parent.Phones.Select(i => i.Phone).ToList();
        // Children
        result.Children = Children.Select(s => new StudentApplication
        {
            Id = s.Id,
            Name = $"{s.User!.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
            Stage = s.Stage!.Name ?? null!,
            IsPayed = s.IsPayed ,
            plan = s.PlanId != null ? s.Plan!.Name : null,
            Study_Level = s.StudyLevel!.Level ?? null,
            Photo = string.IsNullOrEmpty(s.User.Photo) ? null
                    : $"{httpContextAccessor.HttpContext?.Request.Scheme}://{httpContextAccessor.HttpContext?.Request.Host}/images/{s.User.Photo}",
        }).ToList();

        //// job Discount
        //result.Students_Count = result.Children.Count();
        //if (parent.Job_Discount != null)
        //{
        //    result.Job = parent.Job_Discount.Job;
        //    result.Discount = parent.Job_Discount.Discount;
        //    result.Mex_Students = parent.Job_Discount.Mex_Students;
        //}
        //// all job Discount
        //result.allJob_Discount = await _dbContext.job_Discounts
        //    .Select(j => new AllJob_Discount
        //    {
        //        id = j.Id,
        //        Job = j.Job,
        //        Discount = j.Discount,
        //        Mex_Students = j.Mex_Students
        //    }).ToListAsync(cancellationToken);

        return Result.Success(result);
    }
    // upload parent ProofEmployment file
    public async Task<Result> UploadParentProofEmploymentAsync(uploadParentFile uploadParentFile , CancellationToken cancellationToken = default)
    {
        var parent = await _dbContext.Parents.SingleOrDefaultAsync(p => p.Id == uploadParentFile.Parentid, cancellationToken);
        if (parent == null)
            return Result.Failure(ParentErrors.ParentNotFoundError);
        if (parent.Job_DiscountId != null || parent.IsJobDiscountAccepted)
            return Result.Failure(ParentErrors.ParentAlreadyHaveJobDiscountError);

        var CheckJobId = await _dbContext.job_Discounts.SingleOrDefaultAsync(i => i.Id == uploadParentFile.JobDiscountId);
        if (CheckJobId == null)
            return Result.Failure(JobDiscountErrors.JobDiscountNotFoundError);


        // Ensure the images directory exists
        
            // save file to the files directory

            // اسم الملف بدون الامتداد + استبدال المسافات
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(uploadParentFile.ProofEmploymentFile .FileName).Replace(" ", "_");
            // الامتداد
            string extension = Path.GetExtension(uploadParentFile.ProofEmploymentFile.FileName).ToLower();
            // التاريخ + الساعة والدقيقة
            string today = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
            // تركيب الاسم الجديد
            string FileName = $"{fileNameWithoutExt}_{today}{extension}";

            var filePath = Path.Combine(_filesPath, FileName);
            using var FileStream = File.Create(filePath);
            await uploadParentFile.ProofEmploymentFile.CopyToAsync(FileStream, cancellationToken);
 
            
            parent.ProofEmployment = FileName;
            parent.Job_DiscountIdApply = uploadParentFile.JobDiscountId;
            parent.Job_DiscountNameApply = uploadParentFile.JobDiscountName;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
   
    }
    // display parent children
    public async Task<Result<List<ParentStudent>>> GetParentChildrenAsync(int parentId, CancellationToken cancellationToken = default)
    {
        var students = await _dbContext.Students
            .Include(s => s.User)
            .Where(s => s.ParentId == parentId && s.User!.EmailConfirmed).Select(s => new ParentStudent
            {
                Id = s.Id,
                Name = $"{s.User!.FirstName} {s.User.SecondName} {(s.User.ThirdName != null ? s.User.ThirdName : string.Empty)}".Trim(),
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    
       // var requests = httpContextAccessor.HttpContext?.Request;
        return Result.Success(students);
    }

    // create student apply for test purpose
    public async Task<Result<bool>> CreateStudentApplyAsync(StudentApplyDTO request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }
        var student = await _dbContext.Students.FindAsync(new object[] { request.studentId }, cancellationToken);
        if (student == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }

        // check if student already applied
        var existingApplication = await _dbContext.studentApplies
            .FirstOrDefaultAsync(sa => sa.studentId == request.studentId, cancellationToken);
        if (existingApplication != null)
        {
            _dbContext.studentApplies.Remove(existingApplication);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var plan = await _dbContext.Plans.FindAsync(new object[] { request.planId }, cancellationToken);
        if (plan == null)
        {
            return Result.Failure<bool>(UserErrors.UserNotFoundError);
        }
        var studentApply = new StudentApply
        {
            studentId = request.studentId,
            studentName = request.studentName,
            planId = request.planId,
            scheduleTimeId = request.scheduleTimeId,
            planName = request.planName,
            scheduleTimeName = request.scheduleTimeName,
            ParentId = request.ParentId,
            StudyLevelName = request.StudyLevelName,
            TotlePrice = request.TotlePrice,
            AppliedAt = DateTime.Now

        };
        var courses = new List<StudentApplyCourse>();
        if (request.Courses != null && request.Courses.Any())
        {
            courses = request.Courses.Select(c => new StudentApplyCourse
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                StudentApply = studentApply
            }).ToList();
        }
        studentApply.Courses = courses;
        await _dbContext.studentApplies.AddAsync(studentApply, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

}




public class StudentApplyDTO
{

    public string studentName { get; set; }
    public int studentId { get; set; }
    public int planId { get; set; }

    public int? scheduleTimeId { get; set; }
    public string planName { get; set; }
    public string? scheduleTimeName { get; set; }
    public int ParentId { get; set; }
    public string StudyLevelName { get; set; }
    public decimal TotlePrice { get; set; }

    public ICollection<StudentApplyCourseDTO>? Courses { get; set; } = new List<StudentApplyCourseDTO>();

}

public class StudentApplyCourseDTO
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }

}