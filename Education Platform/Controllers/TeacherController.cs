using Education_Platform.Entity.Teacher;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TeacherController(ITeacherServices teacherServices) : ControllerBase
{
    private readonly ITeacherServices teacherServices = teacherServices;

    [HttpPost("Create-teacher")]
    public async Task<IActionResult> CreateTeacher([FromForm] CreateTeacher teacher)
    {
        var result = await teacherServices.CreateTeacherAsync(teacher);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("Update-teacher")]
    public async Task<IActionResult> UpdateTeacher([FromForm] UpdateTeacher teacher, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.UpdateTeacherAsync(teacher, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-teacher/{id:int}")]
    public async Task<IActionResult> DeleteTeacher(int id, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.DeleteTeacherAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

}
