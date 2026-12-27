using GamingHubCheckIn.AppLogic.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController : ControllerBase
{
    private readonly IDashboardQueries _queries;

    public DashboardController(IDashboardQueries queries)
    {
        _queries = queries;
    }

    [HttpGet]
    [ProducesResponseType<DashboardOverview>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardOverview>> Get(CancellationToken ct)
    {
        return Ok(await _queries.GetOverviewAsync(ct));
    }
}