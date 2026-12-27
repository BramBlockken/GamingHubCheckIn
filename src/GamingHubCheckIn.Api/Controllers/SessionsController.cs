using GamingHubCheckIn.Api.Mapping;
using GamingHubCheckIn.AppLogic.FrontDesk;
using GamingHubCheckIn.Contracts.FrontDesk;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionsController : ControllerBase
{
    private readonly FrontDeskService _frontDesk;

    public SessionsController(FrontDeskService frontDesk)
    {
        _frontDesk = frontDesk;
    }

    /// <summary>Checkt een student in: bestaand (studentId) of nieuw (fullName).</summary>
    [HttpPost]
    [ProducesResponseType<CheckInResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CheckInResponse>> CheckIn(CheckInRequest request, CancellationToken ct)
    {
        var result = await _frontDesk.CheckInAsync(request.StudentId, request.FullName, ct);
        return result.IsSuccess ? Ok(new CheckInResponse(result.Value)) : this.ToProblem(result.Error);
    }

    [HttpPost("{sessionId:int}/checkout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckOut(int sessionId, CheckOutRequest request, CancellationToken ct)
    {
        var mode = request.ReturnAll ? CheckOutMode.ReturnAll
            : request.Force ? CheckOutMode.Force
            : CheckOutMode.Normal;

        var result = await _frontDesk.CheckOutAsync(sessionId, mode, ct);
        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }

    [HttpPost("{sessionId:int}/loans")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> LendItem(int sessionId, LendItemRequest request, CancellationToken ct)
    {
        var result = await _frontDesk.LendItemAsync(sessionId, request.ItemId, ct);
        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }
}
