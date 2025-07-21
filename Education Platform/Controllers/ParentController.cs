using Education_Platform.Entity.Parent;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ParentController ( IParentServices parentServices): ControllerBase
{
    private readonly IParentServices parentServices = parentServices;

    [HttpPost("create-parent")]
    public async Task<IActionResult> CreateParentAsync([FromBody] CreateParent request, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.CreateParentAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpPut("update-parent")]
    public async Task<IActionResult> UpdateParentAsync([FromBody] UpdateParent request, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.UpdateParentAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpDelete("delete-parent/{id}")]
    public async Task<IActionResult> DeleteParentAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await parentServices.DeleteParentAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }


}
