namespace GamingHubCheckIn.AppLogic.Students;

public interface IStudentQueries
{
    /// <summary>
    /// Zoekt studenten op naam. Zonder zoekterm: de studenten die het laatst langskwamen.
    /// </summary>
    Task<IReadOnlyList<StudentSearchModel>> SearchAsync(string? term, int limit, CancellationToken ct = default);
}
