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


    //[HttpGet("Onlin-plan-Details/{planId:int}")]
    //public async Task<IActionResult> GetPlanDetails(int planId ,CancellationToken cancellationToken)
    //{
    //    var result = await subscriptionServices.GetOnlinPlanDetailsAsync(planId ,cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}


    [HttpPost("onlin-School-finly-price")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetStudentPlanPrice([FromBody] GetPlanPrice request, CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.GetStudentPlanPriceAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use EnrollStudentInPlanAsync
    [HttpPost("enroll-student-in-Onlin-School")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> EnrollStudentInOnlinSchoolAsync([FromBody] EnrollStudentInPlan enrollStudentInPlan, CancellationToken cancellationToken)
    {
        var result = await subscriptionServices.EnrollStudentInOnlinPlanAsync(enrollStudentInPlan, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
 
    [HttpPost("All-Courses-plans-to-Enroll")]
    [Authorize(Roles = $"{DefaultRoles.Parent},{DefaultRoles.Admin}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public async Task<IActionResult> CoursesDetailsToEnrollAsync([FromBody] EnrollStudentInPlanCourse request, CancellationToken cancellationToken)
    {
        var result = await courseServices.GetCoursesDetailsToEnrollAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("enroll-student-Course")]
    [Authorize(Roles = $"{DefaultRoles.Student},{DefaultRoles.Admin},{DefaultRoles.Parent}", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> EnrollStudentInCourseAsync(EnrollStudentInCourse enrollStudentInCourse, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.EnrollStudentInCourseAsync(enrollStudentInCourse, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

}
