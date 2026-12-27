using Microsoft.Extensions.Configuration;

namespace GamingHubCheckIn.Infrastructure.Persistence;

/// <summary>Welke database hoort bij dit verzoek? Normaal altijd dezelfde, in de demo één per bezoeker.</summary>
public interface IDatabaseLocation
{
    string? ConnectionString { get; }
}

internal sealed class ConfiguredDatabaseLocation(IConfiguration configuration) : IDatabaseLocation
{
    public string? ConnectionString => configuration.GetConnectionString("Default");
}
