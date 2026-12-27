using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Infrastructure.Persistence;

namespace GamingHubCheckIn.Infrastructure.Repositories;

internal sealed class ActivityRepository : IActivityRepository
{
    private readonly AppDbContext _context;

    public ActivityRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(ActivityEntry entry)
    {
        _context.ActivityEntries.Add(entry);
    }
}
