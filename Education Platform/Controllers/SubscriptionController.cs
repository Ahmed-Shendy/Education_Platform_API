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


    [HttpGet("plans-Details/{planId:int}")]
    public async Task<IActionResult> GetPlanDetails(int planId ,CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.GetPlanDetailsAsync(planId ,cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


    [HttpGet("student-plan-price")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> GetStudentPlanPrice([FromBody] GetPlanPrice request, CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.GetStudentPlanPriceAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EnrollStudentInPlanAsync
    [HttpPost("enroll-student-in-plan")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> EnrollStudentInPlanAsync([FromBody] EnrollStudentInPlan request, CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.EnrollStudentInPlanAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCoursesDetailsToEnrollAsync 
    [HttpGet("Price-in-planOnlinCourses")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> CoursesDetailsToEnrollAsync([FromBody] EnrollStudentInPlanCourse request, CancellationToken cancellationToken)
    {
        var result = await courseServices.GetCoursesDetailsToEnrollAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

}
