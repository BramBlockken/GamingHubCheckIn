using GamingHubCheckIn.Domain.Sessions;

namespace GamingHubCheckIn.AppLogic.Abstractions;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Session?> GetActiveByStudentIdAsync(int studentId, CancellationToken ct = default);
    Task<Session?> GetSessionWithOpenLoanForItemAsync(int itemId, CancellationToken ct = default);
    void Add(Session session);
}
