using Education_Platform.Abstractions;
using Education_Platform.Entity.Plans;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SubscriptionController(ISubscriptionServices subscriptionServices , ICourseServices courseServices) : ControllerBase
{
    private readonly ISubscriptionServices subscriptionServices = subscriptionServices;
    private readonly ICourseServices courseServices = courseServices;

    // use GetPlanDetailsAsync


    [HttpGet("Onlin-plan-Details/{planId:int}")]
    public async Task<IActionResult> GetPlanDetails(int planId ,CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.GetOnlinPlanDetailsAsync(planId ,cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


    [HttpPost("onlin-plan-finly-price")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentPlanPrice([FromBody] GetPlanPrice request, CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.GetStudentPlanPriceAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EnrollStudentInPlanAsync
    [HttpPost("enroll-student-in-Onlin-plan")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> EnrollStudentInOnlinPlanAsync([FromBody] EnrollStudentInPlan enrollStudentInPlan, CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.EnrollStudentInOnlinPlanAsync(enrollStudentInPlan, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCoursesDetailsToEnrollAsync 
    [HttpPost("Price-in-Courses-plans")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> CoursesDetailsToEnrollAsync([FromBody] EnrollStudentInPlanCourse request, CancellationToken cancellationToken)
    {
        var result = await courseServices.GetCoursesDetailsToEnrollAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

}
