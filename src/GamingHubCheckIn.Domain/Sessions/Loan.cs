using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Sessions;

public sealed class Loan : Entity
{
    public int SessionId { get; private set; }
    public int ItemId { get; private set; }
    public DateTime LoanedAt { get; private set; }
    public DateTime? ReturnedAt { get; private set; }

    public bool IsOpen => ReturnedAt is null;

    private Loan() { }

    internal static Loan Create(int itemId, DateTime now) =>
        new() { ItemId = itemId, LoanedAt = now };

    internal void Return(DateTime now)
    {
        if (!IsOpen)
            throw new InvalidOperationException("Lening is al teruggebracht.");
        ReturnedAt = now;
    }
}