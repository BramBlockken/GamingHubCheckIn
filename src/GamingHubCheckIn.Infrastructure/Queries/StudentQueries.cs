using GamingHubCheckIn.AppLogic.Students;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Queries;

internal sealed class StudentQueries : IStudentQueries
{
    private readonly AppDbContext _context;

    public StudentQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StudentSearchModel>> SearchAsync(string? term, int limit, CancellationToken ct = default)
    {
        var query = _context.Students.AsNoTracking();

        var search = term?.Trim().ToLower();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(s => s.FullName.ToLower().Contains(search));

        return await query
            .OrderByDescending(s => s.LastSeenAt)
            .Take(limit)
            .Select(s => new StudentSearchModel(
                s.Id,
                s.FullName,
                s.LastSeenAt,
                _context.Sessions.Any(session => session.StudentId == s.Id && session.CheckedOutAt == null)))
            .ToListAsync(ct);
    }
}
