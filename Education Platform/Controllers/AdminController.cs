using Education_Platform.Entity.Admin;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AdminController (IAdminServices adminServices) : ControllerBase
{
    private readonly IAdminServices adminServices = adminServices;
    [HttpPost("create-Admin")]
    public async Task<IActionResult> CreateAdminAsync([FromBody] CreateAdmin request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateAdminAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpPut("update-Admin")]
    public async Task<IActionResult> UpdateAdminAsync([FromBody] UpdateAdmin request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateAdminAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-Admin/{id}")]
    public async Task<IActionResult> DeleteAdminAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteAdminAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-academic-year")]
    public async Task<IActionResult> CreateAcademicYearAsync([FromBody] CreateAcademicYear request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateAcademicYearAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-plan")]
    public async Task<IActionResult> CreatePlanAsync([FromBody] CreatePlan createPlan, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreatePlanAsync(createPlan, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-stage")]
    public async Task<IActionResult> CreateStageAsync([FromBody] CreateStage request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateStageAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-study-level")]
    public async Task<IActionResult> CreateStudyLevelAsync([FromBody] CreateStudyLevel request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateStudyLevelAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-plan-levels")]
    public async Task<IActionResult> CreatePlanLevelsAsync([FromBody] CreatePlan_Levels request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreatePlan_LevelsAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-plan-levels")]
    public async Task<IActionResult> UpdatePlanLevelsAsync([FromBody] UpdatePlan_Levels request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdatePlan_LevelsAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-school-class")]
    public async Task<IActionResult> CreateSchoolClassAsync([FromBody] CreateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateSchoolClassAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-school-class")]
    public async Task<IActionResult> UpdateSchoolClassAsync([FromBody] UpdateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateSchoolClassAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-school-class/{id}")]
    public async Task<IActionResult> DeleteSchoolClassAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteSchoolClassAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-course")]
    public async Task<IActionResult> CreateCourseAsync([FromBody] CreateCourse request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateCourseAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-course")]
    public async Task<IActionResult> UpdateCourseAsync([FromBody] UpdateCourse request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateCourseAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-course-to-plan/{courseId}/{planId}")]
    public async Task<IActionResult> AddCourseToPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddCourseToPlanAsync(courseId, planId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-course-from-plan/{courseId}/{planId}")]
    public async Task<IActionResult> DeleteCourseFromPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteCourseFromPlanAsync(courseId, planId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-course/{id}")]
    public async Task<IActionResult> DeleteCourseAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteCourseAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-course-to-academic-year/{courseId}/{academicYearId}")]
    public async Task<IActionResult> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddCourseToAcademicYearAsync(courseId, academicYearId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-exam")]
    public async Task<IActionResult> AddExamAsync([FromForm] CreateExam request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddExamAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-exam")]
    public async Task<IActionResult> UpdateExamAsync([FromForm] UpdateExam request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateExamAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-exam/{id}")]
    public async Task<IActionResult> DeleteExamAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteExamAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
