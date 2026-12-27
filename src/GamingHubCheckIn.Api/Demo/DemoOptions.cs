namespace GamingHubCheckIn.Api.Demo;

/// <summary>Instellingen van de openbare demo. Staat standaard uit.</summary>
public sealed class DemoOptions
{
    public const string Section = "Demo";

    public bool Enabled { get; init; }
    public string Folder { get; init; } = Path.Combine(Path.GetTempPath(), "gaminghub-demo");
    public int MaxVisitors { get; init; } = 200;
    public TimeSpan Lifetime { get; init; } = TimeSpan.FromHours(2);
    public int RequestsPerMinute { get; init; } = 120;
}
