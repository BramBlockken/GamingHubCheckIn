using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Activity;

/// <summary>
/// Eén regel in het activiteitenlog: wat er gebeurde, wanneer, en tijdens wiens dienst.
/// Het log wordt alleen aangevuld, nooit aangepast.
/// </summary>
public sealed class ActivityEntry : Entity
{
    public DateTime OccurredAt { get; private set; }
    public int ShiftId { get; private set; }
    public ActivityAction Action { get; private set; }
    public int? StudentId { get; private set; }
    public int? ItemId { get; private set; }

    private ActivityEntry() { } // voor EF Core

    public static ActivityEntry Record(
        DateTime occurredAt,
        int shiftId,
        ActivityAction action,
        int? studentId = null,
        int? itemId = null) => new()
    {
        OccurredAt = occurredAt,
        ShiftId = shiftId,
        Action = action,
        StudentId = studentId,
        ItemId = itemId
    };
}
