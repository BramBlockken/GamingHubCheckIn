using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Shifts;

/// <summary>
/// Een dienst van een vrijwilliger aan de balie. Alle scans tijdens de dienst
/// worden aan deze vrijwilliger gekoppeld via het activiteitenlog.
/// </summary>
public sealed class VolunteerShift : Entity
{
    public const int MaxNameLength = 100;

    public string VolunteerName { get; private set; } = string.Empty;
    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }

    public bool IsActive => EndedAt is null;

    private VolunteerShift() { } // voor EF Core

    public static Result<VolunteerShift> Start(string? volunteerName, DateTime now)
    {
        var name = volunteerName?.Trim() ?? string.Empty;

        if (name.Length == 0)
            return Result.Failure<VolunteerShift>(VolunteerShiftErrors.NameRequired);

        if (name.Length > MaxNameLength)
            return Result.Failure<VolunteerShift>(VolunteerShiftErrors.NameTooLong);

        return Result.Success(new VolunteerShift { VolunteerName = name, StartedAt = now });
    }

    public void End(DateTime now) => EndedAt ??= now;
}

public static class VolunteerShiftErrors
{
    public static readonly Error NameRequired = new("Shift.NameRequired", "Vul je naam in.");
    public static readonly Error NameTooLong = new("Shift.NameTooLong", "Deze naam is te lang.");
}
