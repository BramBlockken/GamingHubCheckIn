using GamingHubCheckIn.AppLogic.Students;
using Microsoft.AspNetCore.Mvc;

namespace GamingHubCheckIn.Api.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController : ControllerBase
{
    private const int MaxResults = 8;

    private readonly IStudentQueries _queries;

    public StudentsController(IStudentQueries queries)
    {
        _queries = queries;
    }

    /// <summary>Zoekt studenten op naam; zonder zoekterm de meest recente bezoekers.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<StudentSearchModel>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StudentSearchModel>>> Search([FromQuery] string? search, CancellationToken ct)
    {
        return Ok(await _queries.SearchAsync(search, MaxResults, ct));
    }
}
