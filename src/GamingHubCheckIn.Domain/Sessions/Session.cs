using GamingHubCheckIn.Domain.Common;
using GamingHubCheckIn.Domain.Items;

namespace GamingHubCheckIn.Domain.Sessions;

public sealed class Session : Entity
{
    private readonly List<Loan> _loans = new();

    public int StudentId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public DateTime? CheckedOutAt { get; private set; }
    public bool WasForcedCheckOut { get; private set; }

    public IReadOnlyCollection<Loan> Loans => _loans.AsReadOnly();
    public IEnumerable<Loan> OpenLoans => _loans.Where(l => l.IsOpen);
    public bool IsActive => CheckedOutAt is null;

    private Session() { }

    public static Session Start(int studentId, DateTime now) =>
        new() { StudentId = studentId, CheckedInAt = now };

    public Result LendItem(Item item, DateTime now)
    {
        if (!IsActive) return Result.Failure(SessionErrors.NotActive);
        if (!item.IsActive) return Result.Failure(SessionErrors.ItemNotAvailable);

        _loans.Add(Loan.Create(item.Id, now));
        return Result.Success();
    }

    public Result ReturnItem(int itemId, DateTime now)
    {
        var loan = _loans.SingleOrDefault(l => l.ItemId == itemId && l.IsOpen);
        if (loan is null) return Result.Failure(SessionErrors.ItemNotLentInSession);

        loan.Return(now);
        return Result.Success();
    }

    public Result CheckOut(DateTime now)
    {
        if (!IsActive) return Result.Failure(SessionErrors.NotActive);
        if (OpenLoans.Any()) return Result.Failure(SessionErrors.OpenLoansRemaining);

        CheckedOutAt = now;
        return Result.Success();
    }

    /// <summary>
    /// Door de staff: sluit de sessie ook als er nog items openstaan.
    /// Die leningen blijven open en vallen zo op als "vermist".
    /// </summary>
    public Result ForceCheckOut(DateTime now)
    {
        if (!IsActive) return Result.Failure(SessionErrors.NotActive);

        CheckedOutAt = now;
        WasForcedCheckOut = true;
        return Result.Success();
    }
}