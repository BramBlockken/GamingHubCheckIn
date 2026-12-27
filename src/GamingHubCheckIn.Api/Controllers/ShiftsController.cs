using GamingHubCheckIn.Api.Mapping;
using GamingHubCheckIn.AppLogic.Shifts;
using GamingHubCheckIn.Contracts.Shifts;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Controllers;

[ApiController]
[Route("api/shifts")]
public sealed class ShiftsController : ControllerBase
{
    private readonly ShiftService _shiftService;

    public ShiftsController(ShiftService shiftService)
    {
        _shiftService = shiftService;
    }

    /// <summary>Start een dienst. Een eventuele lopende dienst wordt automatisch afgesloten.</summary>
    [HttpPost]
    [ProducesResponseType<ShiftModel>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShiftModel>> Start(StartShiftRequest request, CancellationToken ct)
    {
        var result = await _shiftService.StartAsync(request.VolunteerName, ct);
        return result.IsSuccess ? Ok(result.Value) : this.ToProblem(result.Error);
    }

    [HttpPost("current/end")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> End(CancellationToken ct)
    {
        var result = await _shiftService.EndCurrentAsync(ct);
        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }
}
