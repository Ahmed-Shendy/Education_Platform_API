using Education_Platform.Entity.Plans;
using Education_Platform.Services.IServices;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Education_Platform.Services;

public class SubscriptionServices(ApplicationDbContext applicationDbContext) : ISubscriptionServices
{
    private readonly ApplicationDbContext _dbcontext = applicationDbContext;


    // add plan Details (all study level in each plan and final price)
    // Add this method to SharedServices class
    public async Task<Result<List<PlanDetails>>> GetOnlinPlanDetailsAsync(int planId ,CancellationToken cancellationToken = default)
    {
        if (planId != 2)
            return Result.Failure<List<PlanDetails>>(PlanErrors.PlanNotFoundError);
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
    // Get student price to pay for online school plan = 2
    public async Task<Result<ReturnPrice>> GetStudentPlanPriceAsync(GetPlanPrice request, CancellationToken cancellationToken = default)
    {
        if (request.PlanId != 2)
            return Result.Failure<ReturnPrice>(PlanErrors.PlanNotFoundError);

 

        var returnPrice = new ReturnPrice(); // Initialize the returnPrice object
       // returnPrice.IsCanEnrolle = true; // default value

        var student = await _dbcontext.Students
            .Include(i => i.User)
            .Include(i => i.StudyLevel)
            .Include(i => i.Semester)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.parentId && s.User.EmailConfirmed, cancellationToken);
        if (student == null)
            return Result.Failure<ReturnPrice>(StudentErrors.StudentNotFound);
       
        if (student.IsPayed == true && student.PlanId == 2 )
            return Result.Failure<ReturnPrice>(StudentErrors.StudentAlreadyEnrolledInPlanError);

        // if the student is already enrolled in a different plan and has paid, they cannot enroll in another plan
        //if (student.PlanId != null && student.IsPayed == true && student.PlanId != request.PlanId  )
        //    returnPrice.IsCanEnrolle = false;


        var plan = await _dbcontext.Plans
            .Include(p => p.Plans_Levels)
            .ThenInclude(pl => pl.StudyLevel)
            .SingleOrDefaultAsync(p => p.Id ==  2 , cancellationToken);

        if (plan == null)
            return Result.Failure<ReturnPrice>(PlanErrors.PlanNotFoundError);

        var planPrice = plan.Plans_Levels
           .SingleOrDefault(pl => pl.StudylevelId == student.StudyLevelId);
        if (planPrice == null)
            return Result.Failure<ReturnPrice>(PlanErrors.StudyLevelNotFoundError);

        // get courses from the plan and the student level and semester and current academic year
        var courses = await _dbcontext.Courses
            .Include(i => i.CoursesPlans)//.ThenInclude(c => c.Plan)
            .Include(c => c.AcademicYear)
            .Where(c => c.CoursesPlans.Any(cp => cp.PlanId == 2) && c.StudyLevelId == student.StudyLevelId
            && c.SemesterId == student.SemesterId && c.AcademicYear!.IsCurrent == true)
            .AsNoTracking()
            .Select(i => i.Name)
            .ToListAsync(cancellationToken);




        // Set the returnPrice properties
        returnPrice.studentName = student.User.FirstName + " " + student.User.SecondName;
        returnPrice.levelName = student.StudyLevel.Level;
        returnPrice.OldPrice = planPrice.Price; // Set the old price to the final price of the plan level
        returnPrice.FinalPrice = planPrice.Price - (planPrice.Price * planPrice.Discount) ?? 0.0m ;
        returnPrice.studyLevelId = student.StudyLevelId;
        returnPrice.semsterId = student.SemesterId ?? 0;
        returnPrice.semsterName = student.Semester != null ? student.Semester.Name : string.Empty;

        returnPrice.Courses = courses;

        return Result.Success(returnPrice);


        //var parent = student.Parent; // Assuming Parent is a navigation property in Student

        //if (parent == null)
        //    return Result.Failure<ReturnPrice>(ParentErrors.ParentNotFoundError);

        //// Check if a discount code is provided
        //if (!string.IsNullOrEmpty(request.DiscountCode))
        //{
        //    var discountCode = await _dbcontext.discount_Codes
        //        .SingleOrDefaultAsync(dc => dc.Code == request.DiscountCode && dc.IsActive, cancellationToken);
        //    if (discountCode == null)
        //        return Result.Failure<ReturnPrice>(PlanErrors.InvalidJobDiscountError);

        //    if (discountCode.ExpirationDate < DateTime.Now)
        //    {
        //        // DisActivate the discount code if it has expired
        //        discountCode.IsActive = false;
        //        _dbcontext.discount_Codes.Update(discountCode);
        //        await _dbcontext.SaveChangesAsync(cancellationToken);
        //        return Result.Failure<ReturnPrice>(PlanErrors.InvalidJobDiscountError);
        //    }

        //    if (discountCode.Max_Uses.HasValue && discountCode.Current_Uses >= discountCode.Max_Uses)
        //    {
        //        // DisActivate the discount code if it has expired
        //        discountCode.IsActive = false;
        //        _dbcontext.discount_Codes.Update(discountCode);
        //        await _dbcontext.SaveChangesAsync(cancellationToken);
        //        return Result.Failure<ReturnPrice>(PlanErrors.DiscountCodeMaxUsesReachedError);
        //    }
        //    discountCode.Current_Uses += 1; // Increment the usage count


        //    //discountCode.total_Profit += returnPrice.FinalPrice * discountCode.Profit_Percentage ; 


        //    _dbcontext.discount_Codes.Update(discountCode);
        //    await _dbcontext.SaveChangesAsync(cancellationToken);

        //    // Apply the discount code to the price

        //    returnPrice.FinalPrice = returnPrice.FinalPrice - (returnPrice.OldPrice * discountCode.Discount);
        //    return Result.Success(returnPrice);

        //}

        //// If the parent has a job discount, apply it to the price
        //if (parent.IsJobDiscountAccepted && parent.Job_Discount != null)
        //{
        //    var discount = parent.Job_Discount.Discount;
        //    if (discount < 0 || discount > 1)
        //        return Result.Failure<ReturnPrice>(PlanErrors.InvalidJobDiscountError);
        //    // Calculate the discounted price

        //    returnPrice.FinalPrice = returnPrice.FinalPrice - (returnPrice.OldPrice * discount );

        //    return Result.Success(returnPrice);
        //}


        // Assuming the Plan has a Price property
        // returnPrice.FinalPrice = price;

    }
    // Add this method to enrol student in onlin plan  
    public async Task<Result<bool>> EnrollStudentInOnlinPlanAsync(EnrollStudentInPlan request , CancellationToken cancellationToken = default)
    {

        if (request.PlanId != 2)
            return Result.Failure<bool>(PlanErrors.PlanNotFoundError);

        if (request.schedulTimeId == null)
            return Result.Failure<bool>(PlanErrors.OnlinePlanMustHaveScheduleTimeError);

        var student = await _dbcontext.Students
            .Include(i => i.StudentCourses)
            .Include (i => i.StudyLevel).ThenInclude(u => u.School_Classes)
            .Include(i => i.User)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.parentId && s.User.EmailConfirmed, cancellationToken);


        if (student == null)
            return Result.Failure<bool>(StudentErrors.StudentNotFound);

        // Check if student is payed for the plan
        //if (student.IsPayed == true && request.PlanId == student.PlanId)
        //    return Result.Failure<bool>(StudentErrors.StudentAlreadyEnrolledInPlanError);


        var plan = await _dbcontext.Plans
            .Include(p => p.Plans_Levels)
                .ThenInclude(pl => pl.StudyLevel)
            .SingleOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken);

        if (plan == null)
            return Result.Failure<bool>(PlanErrors.PlanNotFoundError);

        var _Level = plan.Plans_Levels
           .SingleOrDefault(pl => pl.StudylevelId == student.StudyLevelId);
        if (_Level == null)
            return Result.Failure<bool>(PlanErrors.StudyLevelNotFoundError);

        student.PlanId = request.PlanId;
        student.IsPayed = true;
        student.ScheduleTimeId = request.schedulTimeId;

        // Enroll the student in the courses associated with the plan

        var courses = await _dbcontext.Courses
            .Include(i => i.CoursesPlans)
            .Include(c => c.AcademicYear)
            .Where(c => c.CoursesPlans.Any(cp => cp.PlanId == 2) && c.StudyLevelId == student.StudyLevelId
            && c.SemesterId == student.SemesterId &&  c.AcademicYear!.IsCurrent == true)
            .AsNoTracking()
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);
        if (courses.Count == 0)
            return Result.Failure<bool>(PlanErrors.NoCoursesFoundForPlanError);

        var enrollments = new List<StudentCourse>();
        foreach (var course in courses)
        {
            // Check if the student is already enrolled in the course
            if (student.StudentCourses.Any(sc => sc.CourseId == course))
                continue; // Skip if already enrolled
            var enrollment = new StudentCourse
            {
                StudentId = student.Id,
                CourseId = course,
                IsPayed = true, // Assuming the student has paid for the course
            };
            enrollments.Add(enrollment);
        }
        // add student to school class
        if ( student.School_ClassId == null)
        {
            var schoolClass = await _dbcontext.school_Classes
                .Include(i => i.Students)
                .FirstOrDefaultAsync(sc => sc.StudyLevelId == student.StudyLevelId && sc.Students.Count() < sc.Capacity, cancellationToken);

            if (schoolClass == null)
            {
                int classNumber = await _dbcontext.school_Classes
                         .CountAsync(sc => sc.StudyLevelId == student.StudyLevelId, cancellationToken) + 1;

                // create a new school class for the student level
                var newClass = new School_Class
                {
                    Name = $"Class_{student.StudyLevel.Level}/{classNumber}",
                    StudyLevelId = student.StudyLevelId,
                    Capacity = student.StudyLevel.MaxStudntNumber
                };


                student.school_Class = newClass;
               // await _dbcontext.school_Classes.AddAsync(newClass, cancellationToken);

                
            }
            else
            {
                student.School_ClassId = schoolClass.Id;
            }
        }

        // add the new enrollments to the database
        _dbcontext.Students.Update(student);
        if (enrollments.Count > 0)
            await _dbcontext.StudentCourses.AddRangeAsync(enrollments , cancellationToken);
        await _dbcontext.SaveChangesAsync(cancellationToken);

        // delete from StudentApply if exists
        var studentApply = await _dbcontext.studentApplies
           // .Include(i => i.StudentApplyCourses)
            .FirstOrDefaultAsync(sa => sa.studentId == request.studentId, cancellationToken);
        if (studentApply != null)
        {
          
             _dbcontext.studentApplies.Remove(studentApply);
            await _dbcontext.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(true);
    }
}
