using Education_Platform.Entity.ContactUs;
using Education_Platform.Services.IServices;
using Hangfire;
using Mapster;

namespace Education_Platform.Services;

public class ContactUsServices(
    ApplicationDbContext applicationDbContext ,
    IHttpContextAccessor httpContextAccessor ,
    IEmailService emailService

    ) : IContactUsServices
{
    private readonly ApplicationDbContext _dbcontext = applicationDbContext;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IEmailService _emailService = emailService;


    // Add User Problem 
    public async Task<Result<bool>> AddProblemAsync(UserProblem request , string userid, CancellationToken cancellationToken = default)
    {
       if (string.IsNullOrEmpty(request.Problem) || request.Problem.Length < 10)
       {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
       if (string.IsNullOrEmpty(userid))
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
        if (await _dbcontext.contactUs.AnyAsync(c => c.UserId == userid && c.Problem == request.Problem))
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsAlreadyExistsError);
        }
        // Create a new ContactUs entry
        var contactUsEntry = new ContactUs
        {
            UserId = userid,
            Problem = request.Problem
        };

        _dbcontext.contactUs.Add(contactUsEntry);
        await _dbcontext.SaveChangesAsync();
        return Result.Success<bool>(true);
    }
    // Get User Problem by UserId
    public async Task<Result<List<GetUserProblem>>> GetUserProblemsAsync(string userId , CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return Result.Failure<List<GetUserProblem>>(ContactUsErrors.ContactUsNotFoundError);
        }
        var userProblems = await _dbcontext.contactUs
            .Where(c => c.UserId == userId)
            .Select(List => new GetUserProblem
            {
                Id = List.Id,
                CreatedAt = List.CreatedAt,
                Problem = List.Problem,
                Response = List.Response
            })
            .ToListAsync();
        //if (userProblems.Count == 0)
        //{
        //    return Result.Failure<List<GetUserProblem>>(ContactUsErrors.ContactUsNotFoundError);
        //}
        return Result.Success(userProblems);
    }
    // delete problem by user
    public async Task<Result<bool>> DeleteProblemAsync(int Problemid, string userId, CancellationToken cancellationToken = default)
    {
        var contactUsEntry = await _dbcontext.contactUs.FindAsync(Problemid);
        if (contactUsEntry == null || contactUsEntry.UserId != userId)
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
        // Check if user is authorized to delete this problem
        if (contactUsEntry.UserId != userId)
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
        _dbcontext.contactUs.Remove(contactUsEntry);
        await _dbcontext.SaveChangesAsync();
        return Result.Success(true);
    }
    // Delete problem by admin
    public async Task<Result<bool>> DeleteProblemByAdminAsync(int Problemid , CancellationToken cancellationToken = default)
    {
        var contactUsEntry = await _dbcontext.contactUs.FindAsync(Problemid);
        if (contactUsEntry == null)
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
        _dbcontext.contactUs.Remove(contactUsEntry);
        await _dbcontext.SaveChangesAsync();
        return Result.Success(true);
    }
    // Get unsolved problems for admin
    public async Task<Result<List<GetUserProblemByAdmin>>> GetAllProblemsAsync(CancellationToken cancellationToken = default)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        var allProblems = await _dbcontext.contactUs.Include(List => List.User )
            .Select(List => new GetUserProblemByAdmin
            {
                Id = List.Id,
                CreatedAt = List.CreatedAt,
                Problem = List.Problem,
                userEmail = List.User.Email,
                userName = $"{List.User.FirstName} {List.User.SecondName}",
                Photo = List.User.Photo != null
                    ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/images/{List.User.Photo}"
                    : null!

            })
            .ToListAsync();
        //if (allProblems.Count == 0)
        //{
        //    return Result.Failure<List<GetUserProblemByAdmin>>(ContactUsErrors.ContactUsNotFoundError);
        //}
        return Result.Success(allProblems);
    }
    // Get solved problems for admin
    public async Task<Result<List<GetUserProblemByAdmin>>> GetSolvedProblemsAsync(CancellationToken cancellationToken = default)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        var solvedProblems = await _dbcontext.contactUs.Include(List => List.User)
            .Where(List => List.IsResolved == true)
            .Select(List => new GetUserProblemByAdmin
            {
                Id = List.Id,
                CreatedAt = List.CreatedAt,
                Problem = List.Problem,
                Response = List.Response,
                userEmail = List.User.Email,
                userName = $"{List.User.FirstName} {List.User.SecondName}",
                Photo = List.User.Photo != null
                    ? $"{request!.Scheme}://{request.Host}/GetStaticFiles/images/{List.User.Photo}"
                    : null!
            })
            .ToListAsync(cancellationToken);
        //if (solvedProblems.Count == 0)
        //{
        //    return Result.Failure<List<GetUserProblemByAdmin>>(ContactUsErrors.ContactUsNotFoundError);
        //}
        return Result.Success(solvedProblems);
    }
    // resolve problem by admin
    public async Task<Result<bool>> ResolveProblemAsync(UserProblemResponse request , CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Response) || request.Response.Length < 10)
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
        var contactUsEntry = await _dbcontext.contactUs.SingleOrDefaultAsync(i => i.Id ==  request.Id , cancellationToken);
        if (contactUsEntry == null)
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsNotFoundError);
        }
        if (contactUsEntry.IsResolved)
        {
            return Result.Failure<bool>(ContactUsErrors.ContactUsAlreadySolvedError);
        }
        // send email to user
        // إرسال الرد على الإيميل
        
        BackgroundJob.Enqueue(() => 
            _emailService.SendEmailAsync(request.Email, "Reply to your problem", request.Response));
        
        contactUsEntry.Response = request.Response;
        contactUsEntry.IsResolved = true;

        _dbcontext.contactUs.Update(contactUsEntry);
        await _dbcontext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

}
