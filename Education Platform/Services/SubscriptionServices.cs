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
    public async Task<Result<List<PlanDetails>>> GetPlanDetailsAsync(int planId ,CancellationToken cancellationToken = default)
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
    // Get student price to pay for plan
    public async Task<Result<ReturnPrice>> GetStudentPlanPriceAsync(GetPlanPrice request, CancellationToken cancellationToken = default)
    {
        var returnPrice = new ReturnPrice(); // Initialize the returnPrice object

        var student = await _dbcontext.Students
            .Include(i => i.User)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.parentId, cancellationToken);
        if (student == null)
            return Result.Failure<ReturnPrice>(StudentErrors.StudentNotFound);

        var plan = await _dbcontext.Plans
            .Include(p => p.Plans_Levels)
            .ThenInclude(pl => pl.StudyLevel)
            .SingleOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken);

        if (plan == null)
            return Result.Failure<ReturnPrice>(PlanErrors.PlanNotFoundError);

        var planPrice = plan.Plans_Levels
           .SingleOrDefault(pl => pl.StudylevelId == student.StudyLevelId);
        if (planPrice == null)
            return Result.Failure<ReturnPrice>(PlanErrors.StudyLevelNotFoundError);

        returnPrice.OldPrice = planPrice.Price; // Set the old price to the final price of the plan level
        returnPrice.FinalPrice = planPrice.Price - (planPrice.Price * planPrice.Discount) ?? 0.0m ;
      //  var price = returnPrice.FinalPrice;

        // Check if the student is enrolled in the plan
        //if (student.PlanId != request.PlanId)
        //    return Result.Failure<ReturnPrice>(PlanErrors.StudentNotEnrolledInPlanError);

        // check if parent have job discount
        var parent = await _dbcontext.Parents
            .Include(p => p.Job_Discount)
            .SingleOrDefaultAsync(p => p.Id == request.parentId, cancellationToken);

        if (parent == null)
            return Result.Failure<ReturnPrice>(ParentErrors.ParentNotFoundError);


        // Check if a discount code is provided
        if (!string.IsNullOrEmpty(request.DiscountCode))
        {
            var discountCode = await _dbcontext.discount_Codes
                .SingleOrDefaultAsync(dc => dc.Code == request.DiscountCode && dc.IsActive, cancellationToken);
            if (discountCode == null)
                return Result.Failure<ReturnPrice>(PlanErrors.InvalidJobDiscountError);

            if (discountCode.ExpirationDate < DateTime.Now)
            {
                // DisActivate the discount code if it has expired
                discountCode.IsActive = false;
                _dbcontext.discount_Codes.Update(discountCode);
                await _dbcontext.SaveChangesAsync(cancellationToken);
                return Result.Failure<ReturnPrice>(PlanErrors.InvalidJobDiscountError);
            }

            if (discountCode.Max_Uses.HasValue && discountCode.Current_Uses >= discountCode.Max_Uses)
            {
                // DisActivate the discount code if it has expired
                discountCode.IsActive = false;
                _dbcontext.discount_Codes.Update(discountCode);
                await _dbcontext.SaveChangesAsync(cancellationToken);
                return Result.Failure<ReturnPrice>(PlanErrors.DiscountCodeMaxUsesReachedError);
            }
            discountCode.Current_Uses += 1; // Increment the usage count
            _dbcontext.discount_Codes.Update(discountCode);
            await _dbcontext.SaveChangesAsync(cancellationToken);

            // Apply the discount code to the price
          //  var discountAmount = price * discountCode.Discount;
            returnPrice.FinalPrice = returnPrice.FinalPrice - (returnPrice.OldPrice * discountCode.Discount);
            //price -= discountAmount;
            //returnPrice.FinalPrice = price;
            return Result.Success(returnPrice);

        }

        // If the parent has a job discount, apply it to the price
        if (parent.IsJobDiscountAccepted && parent.Job_Discount != null)
        {
            var discount = parent.Job_Discount.Discount;
            if (discount < 0 || discount > 1)
                return Result.Failure<ReturnPrice>(PlanErrors.InvalidJobDiscountError);
            // Calculate the discounted price

            returnPrice.FinalPrice = returnPrice.FinalPrice - (returnPrice.OldPrice * discount );
           
            return Result.Success(returnPrice);
        }


        // Assuming the Plan has a Price property
       // returnPrice.FinalPrice = price;
        return Result.Success(returnPrice);

    }
    // Add this method to enrol student in onlin plan
    public async Task<Result<bool>> EnrollStudentInPlanAsync(EnrollStudentInPlan request, CancellationToken cancellationToken = default)
    {
        var student = await _dbcontext.Students
            .Include(i => i.User)
            .SingleOrDefaultAsync(s => s.Id == request.studentId && s.ParentId == request.parentId, cancellationToken);


        if (student == null)
            return Result.Failure<bool>(StudentErrors.StudentNotFound);

        // Check if student is payed for the plan
        //if (student.IsPayed == false)
        //    return Result.Failure<bool>(StudentErrors.StudentNotpayed);

        


        //// Check if the student is already enrolled in a plan
        //if (student.PlanId != null && student.PlanId != 0)
        //    return Result.Failure<bool>(PlanErrors.StudentAlreadyEnrolledInPlanError);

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

        _dbcontext.Students.Update(student);
        await _dbcontext.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }

}
