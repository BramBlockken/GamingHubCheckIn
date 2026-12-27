using GamingHubCheckIn.Api.Mapping;
using GamingHubCheckIn.AppLogic.FrontDesk;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Controllers;

[ApiController]
[Route("api/items")]
public sealed class ItemsController : ControllerBase
{
    private readonly FrontDeskService _frontDesk;

    public ItemsController(FrontDeskService frontDesk)
    {
        _frontDesk = frontDesk;
    }

    /// <summary>Neemt een uitgeleend item terug.</summary>
    [HttpPost("{itemId:int}/return")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Return(int itemId, CancellationToken ct)
    {
        var result = await _frontDesk.ReturnItemAsync(itemId, ct);
        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }
}
