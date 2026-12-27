using GamingHubCheckIn.Domain.Shifts;

namespace GamingHubCheckIn.AppLogic.Abstractions;

public interface IShiftRepository
{
    Task<VolunteerShift?> GetActiveAsync(CancellationToken ct = default);
    void Add(VolunteerShift shift);
}
