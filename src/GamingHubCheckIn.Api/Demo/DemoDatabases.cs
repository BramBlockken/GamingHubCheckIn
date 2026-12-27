using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GamingHubCheckIn.Api.Demo;

/// <summary>De database van de bezoeker die dit verzoek deed. Wordt ingevuld door <see cref="DemoMiddleware"/>.</summary>
public sealed class DemoDatabaseLocation : IDatabaseLocation
{
    public string? ConnectionString { get; set; }
}

/// <summary>
/// Beheert één kleine databank per bezoeker. Zo ziet niemand wat iemand anders intypt.
/// Oude databanken worden vanzelf opgeruimd, en als het vol zit maakt de oudste plaats.
/// </summary>
public sealed class DemoDatabases(IOptions<DemoOptions> options, TimeProvider time, ILogger<DemoDatabases> logger)
    : BackgroundService
{
    private readonly DemoOptions _options = options.Value;
    private readonly SemaphoreSlim _creating = new(1, 1);

    /// <summary>Geeft de connection string van deze bezoeker. Bij een eerste bezoek wordt de databank gemaakt.</summary>
    public async Task<string> GetOrCreateAsync(Guid visitor, CancellationToken ct)
    {
        var path = PathFor(visitor);
        if (!File.Exists(path))
        {
            // Een pagina doet meerdere verzoeken tegelijk: maar één ervan mag de databank maken
            await _creating.WaitAsync(ct);
            try
            {
                if (!File.Exists(path))
                    await CreateAsync(path);
            }
            finally
            {
                _creating.Release();
            }
        }

        File.SetLastAccessTimeUtc(path, time.GetUtcNow().UtcDateTime);
        return ConnectionStringFor(path);
    }

    public void Delete(Guid visitor) => DeleteFiles(PathFor(visitor));

    private async Task CreateAsync(string path)
    {
        Directory.CreateDirectory(_options.Folder);
        MakeRoom();

        // Eerst onder een andere naam: een half gevulde databank wordt zo nooit gebruikt
        var temporary = path + ".new";
        DeleteFiles(temporary);

        var builder = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(ConnectionStringFor(temporary));
        await using (var db = new AppDbContext(builder.Options))
        {
            await DemoSeeder.SeedAsync(db, time.GetUtcNow().UtcDateTime);
        }

        File.Move(temporary, path);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5), time);
        do
        {
            try
            {
                CleanUp();
            }
            catch (IOException error)
            {
                logger.LogWarning(error, "Oude demo's opruimen mislukte; volgende keer opnieuw.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private void CleanUp()
    {
        if (!Directory.Exists(_options.Folder))
            return;

        var limit = time.GetUtcNow().UtcDateTime - _options.Lifetime;
        foreach (var path in Directory.GetFiles(_options.Folder, "*.db"))
        {
            if (File.GetLastAccessTimeUtc(path) < limit)
                DeleteFiles(path);
        }
    }

    private void MakeRoom()
    {
        var tooMany = Directory.GetFiles(_options.Folder, "*.db")
            .OrderByDescending(File.GetLastAccessTimeUtc)
            .Skip(_options.MaxVisitors - 1);

        foreach (var path in tooMany)
            DeleteFiles(path);
    }

    private string PathFor(Guid visitor) => Path.Combine(_options.Folder, $"{visitor:N}.db");

    // Zonder pooling blijft er geen bestand open, zodat opruimen altijd lukt
    private static string ConnectionStringFor(string path) => $"Data Source={path};Pooling=False";

    private static void DeleteFiles(string path)
    {
        foreach (var file in new[] { path, path + "-wal", path + "-shm" })
            File.Delete(file);
    }
}
