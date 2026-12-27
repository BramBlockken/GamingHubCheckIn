using GamingHubCheckIn.AppLogic.Dashboard;
using GamingHubCheckIn.AppLogic.Shifts;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Queries;

internal sealed class DashboardQueries : IDashboardQueries
{
    private const int RecentActivityCount = 12;

    private readonly AppDbContext _context;

    public DashboardQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardOverview> GetOverviewAsync(CancellationToken ct = default)
    {
        // 1. Wie is er binnen?
        var activeSessions = await _context.Sessions
            .AsNoTracking()
            .Where(s => s.CheckedOutAt == null)
            .Join(_context.Students,
                session => session.StudentId,
                student => student.Id,
                (session, student) => new { session.Id, session.CheckedInAt, student.FullName })
            .ToListAsync(ct);

        // 2. Alle open leningen, ook die van afgesloten sessies (= vermist)
        var openLoans = await _context.Sessions
            .AsNoTracking()
            .SelectMany(
                session => session.Loans.Where(l => l.ReturnedAt == null),
                (session, loan) => new
                {
                    SessionId = session.Id,
                    session.StudentId,
                    SessionActive = session.CheckedOutAt == null,
                    loan.ItemId,
                    loan.LoanedAt
                })
            .Join(_context.Students,
                loan => loan.StudentId,
                student => student.Id,
                (loan, student) => new
                {
                    loan.SessionId,
                    loan.SessionActive,
                    loan.ItemId,
                    loan.LoanedAt,
                    student.FullName
                })
            .ToListAsync(ct);

        // 3. Alle items
        var items = await _context.Items.AsNoTracking().ToListAsync(ct);

        // 4. Wie staat er aan de balie?
        var currentShift = await _context.VolunteerShifts
            .AsNoTracking()
            .Where(s => s.EndedAt == null)
            .OrderByDescending(s => s.StartedAt)
            .Select(s => new ShiftModel(s.Id, s.VolunteerName, s.StartedAt))
            .FirstOrDefaultAsync(ct);

        // 5. Recente activiteit (Id's; de namen zoeken we hieronder op)
        var recentEntries = await _context.ActivityEntries
            .AsNoTracking()
            .OrderByDescending(a => a.OccurredAt)
            .Take(RecentActivityCount)
            .ToListAsync(ct);

        var studentIds = recentEntries
            .Where(a => a.StudentId.HasValue)
            .Select(a => a.StudentId!.Value)
            .Distinct()
            .ToList();

        var studentNames = await _context.Students
            .AsNoTracking()
            .Where(s => studentIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.FullName, ct);

        var shiftIds = recentEntries.Select(a => a.ShiftId).Distinct().ToList();

        var volunteerNames = await _context.VolunteerShifts
            .AsNoTracking()
            .Where(s => shiftIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.VolunteerName, ct);

        // --- Samenvoegen in het geheugen ---
        var itemsById = items.ToDictionary(i => i.Id);
        var loansByItemId = openLoans.ToDictionary(l => l.ItemId); // uniek dankzij de gefilterde index

        var sessionModels = activeSessions
            .OrderBy(s => s.CheckedInAt)
            .Select(s => new ActiveSessionModel(
                s.Id,
                s.FullName,
                s.CheckedInAt,
                openLoans
                    .Where(l => l.SessionId == s.Id)
                    .Select(l => new LoanedItemModel(
                        l.ItemId,
                        itemsById[l.ItemId].Name,
                        itemsById[l.ItemId].Type,
                        l.LoanedAt))
                    .ToList()))
            .ToList();

        var itemModels = items
            .OrderBy(i => i.Type)
            .ThenBy(i => i.Name)
            .Select(item =>
            {
                loansByItemId.TryGetValue(item.Id, out var loan);

                var status =
                    !item.IsActive ? ItemStatus.Inactive :
                    loan is null ? ItemStatus.Available :
                    loan.SessionActive ? ItemStatus.Lent :
                    ItemStatus.Missing;

                return new ItemStatusModel(
                    item.Id,
                    item.Name,
                    item.Type,
                    status,
                    loan?.FullName,
                    loan?.LoanedAt);
            })
            .ToList();

        var stats = new DashboardStats(
            CheckedIn: sessionModels.Count,
            ItemsLent: itemModels.Count(i => i.Status == ItemStatus.Lent),
            ItemsAvailable: itemModels.Count(i => i.Status == ItemStatus.Available),
            ItemsMissing: itemModels.Count(i => i.Status == ItemStatus.Missing));

        var activityModels = recentEntries
            .Select(a => new ActivityModel(
                a.Id,
                a.OccurredAt,
                a.Action,
                a.StudentId is int studentId ? studentNames.GetValueOrDefault(studentId) : null,
                a.ItemId is int itemId && itemsById.TryGetValue(itemId, out var item) ? item.Name : null,
                volunteerNames.GetValueOrDefault(a.ShiftId)))
            .ToList();

        return new DashboardOverview(currentShift, stats, sessionModels, itemModels, activityModels);
    }
}