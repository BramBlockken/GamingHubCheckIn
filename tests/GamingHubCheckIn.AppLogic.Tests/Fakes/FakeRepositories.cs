using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Domain.Students;

namespace GamingHubCheckIn.AppLogic.Tests.Fakes;

internal sealed class FakeStudentRepository : IStudentRepository
{
    public List<Student> Students { get; } = new();

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Students.FirstOrDefault(s => s.Id == id));

    public void Add(Student student) => Students.Add(student.WithId(Students.Count + 1));
}

internal sealed class FakeSessionRepository : ISessionRepository
{
    public List<Session> Sessions { get; } = new();

    public Task<Session?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Sessions.FirstOrDefault(s => s.Id == id));

    public Task<Session?> GetActiveByStudentIdAsync(int studentId, CancellationToken ct = default) =>
        Task.FromResult(Sessions.FirstOrDefault(s => s.StudentId == studentId && s.IsActive));

    public Task<Session?> GetSessionWithOpenLoanForItemAsync(int itemId, CancellationToken ct = default) =>
        Task.FromResult(Sessions.FirstOrDefault(s => s.Loans.Any(l => l.ItemId == itemId && l.IsOpen)));

    public void Add(Session session) => Sessions.Add(session.WithId(Sessions.Count + 1));
}

internal sealed class FakeItemRepository : IItemRepository
{
    public List<Item> Items { get; } = new();

    public Task<Item?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Items.FirstOrDefault(i => i.Id == id));

    public void Add(Item item) => Items.Add(item.WithId(Items.Count + 1));
}

internal sealed class FakeShiftRepository : IShiftRepository
{
    public List<VolunteerShift> Shifts { get; } = new();

    public Task<VolunteerShift?> GetActiveAsync(CancellationToken ct = default) =>
        Task.FromResult(Shifts.LastOrDefault(s => s.IsActive));

    public void Add(VolunteerShift shift) => Shifts.Add(shift.WithId(Shifts.Count + 1));
}

internal sealed class FakeActivityRepository : IActivityRepository
{
    public List<ActivityEntry> Entries { get; } = new();

    public void Add(ActivityEntry entry) => Entries.Add(entry);
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(0);
    }
}
