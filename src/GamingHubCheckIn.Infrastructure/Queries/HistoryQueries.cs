using GamingHubCheckIn.AppLogic.Dashboard;
using GamingHubCheckIn.AppLogic.History;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Queries;

internal sealed class HistoryQueries : IHistoryQueries
{
    // Begrenzing, zodat een te ruime periode de pagina niet kan laten vastlopen
    private const int MaxRows = 1000;

    private readonly AppDbContext _context;

    public HistoryQueries(AppDbContext context)
    {
        _context = context;
    }

    // ---------- Permanenties ----------

    public async Task<IReadOnlyList<ShiftSummaryModel>> GetShiftsAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        // Alle diensten die (deels) in de periode vallen
        var shifts = await _context.VolunteerShifts
            .AsNoTracking()
            .Where(s => s.StartedAt < to && (s.EndedAt == null || s.EndedAt >= from))
            .OrderByDescending(s => s.StartedAt)
            .ToListAsync(ct);

        var shiftIds = shifts.Select(s => s.Id).ToList();

        var counts = await _context.ActivityEntries
            .AsNoTracking()
            .Where(a => shiftIds.Contains(a.ShiftId))
            .GroupBy(a => a.ShiftId)
            .Select(g => new
            {
                ShiftId = g.Key,
                Actions = g.Count(),
                Loans = g.Count(a => a.Action == ActivityAction.ItemLent)
            })
            .ToDictionaryAsync(x => x.ShiftId, ct);

        return shifts
            .Select(s => new ShiftSummaryModel(
                s.Id,
                s.VolunteerName,
                s.StartedAt,
                s.EndedAt,
                counts.TryGetValue(s.Id, out var c) ? c.Actions : 0,
                counts.TryGetValue(s.Id, out var l) ? l.Loans : 0))
            .ToList();
    }

    // ---------- Uitleningen ----------

    public async Task<IReadOnlyList<LoanHistoryModel>> GetLoansAsync(HistoryFilter filter, CancellationToken ct = default)
    {
        var from = filter.From;
        var to = filter.To;

        var loans = await _context.Sessions
            .AsNoTracking()
            .SelectMany(
                session => session.Loans,
                (session, loan) => new
                {
                    LoanId = loan.Id,
                    loan.ItemId,
                    loan.LoanedAt,
                    loan.ReturnedAt,
                    session.StudentId,
                    SessionClosed = session.CheckedOutAt != null
                })
            .Where(x => x.LoanedAt >= from && x.LoanedAt < to)
            .Join(_context.Students,
                x => x.StudentId,
                student => student.Id,
                (x, student) => new { x.LoanId, x.ItemId, x.LoanedAt, x.ReturnedAt, x.SessionClosed, StudentName = student.FullName })
            .Join(_context.Items,
                x => x.ItemId,
                item => item.Id,
                (x, item) => new { x.LoanId, x.ItemId, x.LoanedAt, x.ReturnedAt, x.SessionClosed, x.StudentName, ItemName = item.Name, ItemType = item.Type })
            .OrderByDescending(x => x.LoanedAt)
            .Take(MaxRows)
            .ToListAsync(ct);

        // Welke dienst gaf het uit, en welke nam het terug? Het log gebruikt exact hetzelfde tijdstip als de lening.
        var itemIds = loans.Select(l => l.ItemId).Distinct().ToList();

        var events = await _context.ActivityEntries
            .AsNoTracking()
            .Where(a => a.ItemId != null
                        && itemIds.Contains(a.ItemId.Value)
                        && a.OccurredAt >= from
                        && (a.Action == ActivityAction.ItemLent || a.Action == ActivityAction.ItemReturned))
            .Select(a => new { a.Action, ItemId = a.ItemId!.Value, a.OccurredAt, a.ShiftId })
            .ToListAsync(ct);

        var shiftByEvent = events
            .GroupBy(e => (e.Action, e.ItemId, e.OccurredAt))
            .ToDictionary(g => g.Key, g => g.First().ShiftId);

        var volunteerNames = await GetVolunteerNamesAsync(events.Select(e => e.ShiftId), ct);

        int? ShiftOf(ActivityAction action, int itemId, DateTime? at) =>
            at is DateTime time && shiftByEvent.TryGetValue((action, itemId, time), out var shiftId) ? shiftId : null;

        var result = loans.Select(l =>
        {
            var lentShift = ShiftOf(ActivityAction.ItemLent, l.ItemId, l.LoanedAt);
            var returnedShift = ShiftOf(ActivityAction.ItemReturned, l.ItemId, l.ReturnedAt);

            var status = l.ReturnedAt is not null ? LoanStatus.Returned
                : l.SessionClosed ? LoanStatus.Missing
                : LoanStatus.Open;

            return new
            {
                LentShift = lentShift,
                ReturnedShift = returnedShift,
                Model = new LoanHistoryModel(
                    l.LoanId,
                    l.ItemName,
                    l.ItemType,
                    l.StudentName,
                    l.LoanedAt,
                    l.ReturnedAt,
                    status,
                    lentShift is int ls ? volunteerNames.GetValueOrDefault(ls) : null,
                    returnedShift is int rs ? volunteerNames.GetValueOrDefault(rs) : null)
            };
        });

        if (filter.ShiftId is int shiftFilter)
            result = result.Where(r => r.LentShift == shiftFilter || r.ReturnedShift == shiftFilter);

        return result
            .Select(r => r.Model)
            .Where(m => Matches(filter.Search, m.StudentName, m.ItemName))
            .ToList();
    }

    // ---------- Alle activiteit ----------

    public async Task<IReadOnlyList<ActivityModel>> GetActivityAsync(HistoryFilter filter, CancellationToken ct = default)
    {
        var from = filter.From;
        var to = filter.To;

        var query = _context.ActivityEntries
            .AsNoTracking()
            .Where(a => a.OccurredAt >= from && a.OccurredAt < to);

        if (filter.ShiftId is int shiftId)
            query = query.Where(a => a.ShiftId == shiftId);

        var entries = await query
            .OrderByDescending(a => a.OccurredAt)
            .Take(MaxRows)
            .ToListAsync(ct);

        var studentIds = entries.Where(a => a.StudentId.HasValue).Select(a => a.StudentId!.Value).Distinct().ToList();
        var itemIds = entries.Where(a => a.ItemId.HasValue).Select(a => a.ItemId!.Value).Distinct().ToList();

        var studentNames = await _context.Students
            .AsNoTracking()
            .Where(s => studentIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.FullName, ct);

        var itemNames = await _context.Items
            .AsNoTracking()
            .Where(i => itemIds.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id, i => i.Name, ct);

        var volunteerNames = await GetVolunteerNamesAsync(entries.Select(a => a.ShiftId), ct);

        return entries
            .Select(a => new ActivityModel(
                a.Id,
                a.OccurredAt,
                a.Action,
                a.StudentId is int sid ? studentNames.GetValueOrDefault(sid) : null,
                a.ItemId is int iid ? itemNames.GetValueOrDefault(iid) : null,
                volunteerNames.GetValueOrDefault(a.ShiftId)))
            .Where(m => Matches(filter.Search, m.StudentName, m.ItemName))
            .ToList();
    }

    // ---------- Helpers ----------

    private async Task<Dictionary<int, string>> GetVolunteerNamesAsync(IEnumerable<int> shiftIds, CancellationToken ct)
    {
        var ids = shiftIds.Distinct().ToList();
        return await _context.VolunteerShifts
            .AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.VolunteerName, ct);
    }

    private static bool Matches(string? search, params string?[] values)
    {
        if (string.IsNullOrWhiteSpace(search))
            return true;

        var term = search.Trim();
        return values.Any(v => v is not null && v.Contains(term, StringComparison.OrdinalIgnoreCase));
    }
}
