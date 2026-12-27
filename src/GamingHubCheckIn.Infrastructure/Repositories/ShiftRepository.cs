using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Repositories;

internal sealed class ShiftRepository : IShiftRepository
{
    private readonly AppDbContext _context;

    public ShiftRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<VolunteerShift?> GetActiveAsync(CancellationToken ct = default)
    {
        return _context.VolunteerShifts
            .Where(s => s.EndedAt == null)
            .OrderByDescending(s => s.StartedAt)
            .FirstOrDefaultAsync(ct);
    }

    public void Add(VolunteerShift shift)
    {
        _context.VolunteerShifts.Add(shift);
    }
}
