using GamingHubCheckIn.AppLogic.Dashboard;
using GamingHubCheckIn.AppLogic.History;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Controllers;

/// <summary>
/// Het logboek: wie leende wat, wanneer, en onder wiens permanentie.
/// <c>from</c> en <c>to</c> zijn tijdstippen met tijdzone (ISO 8601), bv. 2026-12-16T00:00:00+01:00.
/// </summary>
[ApiController]
[Route("api/history")]
public sealed class HistoryController : ControllerBase
{
    private static readonly TimeSpan MaxPeriod = TimeSpan.FromDays(366);

    private readonly IHistoryQueries _queries;

    public HistoryController(IHistoryQueries queries)
    {
        _queries = queries;
    }

    [HttpGet("shifts")]
    [ProducesResponseType<IReadOnlyList<ShiftSummaryModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ShiftSummaryModel>>> Shifts(
        [FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to, CancellationToken ct)
    {
        if (ValidatePeriod(from, to) is { } problem) return problem;
        return Ok(await _queries.GetShiftsAsync(from.UtcDateTime, to.UtcDateTime, ct));
    }

    [HttpGet("loans")]
    [ProducesResponseType<IReadOnlyList<LoanHistoryModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<LoanHistoryModel>>> Loans(
        [FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to,
        [FromQuery] int? shiftId, [FromQuery] string? search, CancellationToken ct)
    {
        if (ValidatePeriod(from, to) is { } problem) return problem;
        return Ok(await _queries.GetLoansAsync(new HistoryFilter(from.UtcDateTime, to.UtcDateTime, shiftId, search), ct));
    }

    [HttpGet("activity")]
    [ProducesResponseType<IReadOnlyList<ActivityModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ActivityModel>>> Activity(
        [FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to,
        [FromQuery] int? shiftId, [FromQuery] string? search, CancellationToken ct)
    {
        if (ValidatePeriod(from, to) is { } problem) return problem;
        return Ok(await _queries.GetActivityAsync(new HistoryFilter(from.UtcDateTime, to.UtcDateTime, shiftId, search), ct));
    }

    private ObjectResult? ValidatePeriod(DateTimeOffset from, DateTimeOffset to)
    {
        if (to <= from)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "History.InvalidPeriod", detail: "Het einde moet na het begin liggen.");

        if (to - from > MaxPeriod)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "History.PeriodTooLong", detail: "Kies een periode van maximaal een jaar.");

        return null;
    }
}
