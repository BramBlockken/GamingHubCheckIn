using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Repositories;

internal sealed class SessionRepository : ISessionRepository
{
    private readonly AppDbContext _context;

    public SessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Sessions
            .Include(s => s.Loans)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public Task<Session?> GetActiveByStudentIdAsync(int studentId, CancellationToken ct = default)
    {
        return _context.Sessions
            .Include(s => s.Loans)
            .FirstOrDefaultAsync(s => s.StudentId == studentId && s.CheckedOutAt == null, ct);
    }

    public Task<Session?> GetSessionWithOpenLoanForItemAsync(int itemId, CancellationToken ct = default)
    {
        return _context.Sessions
            .Include(s => s.Loans)
            .FirstOrDefaultAsync(s => s.Loans.Any(l => l.ItemId == itemId && l.ReturnedAt == null), ct);
    }

    public void Add(Session session)
    {
        _context.Sessions.Add(session);
    }
}