using GamingHubCheckIn.AppLogic.Shifts;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Items;

namespace GamingHubCheckIn.AppLogic.Dashboard;

public sealed record DashboardOverview(
    ShiftModel? CurrentShift,
    DashboardStats Stats,
    IReadOnlyList<ActiveSessionModel> ActiveSessions,
    IReadOnlyList<ItemStatusModel> Items,
    IReadOnlyList<ActivityModel> RecentActivity);

/// <summary>Eén regel uit het activiteitenlog, met namen in plaats van Id's.</summary>
public sealed record ActivityModel(
    int Id,
    DateTime OccurredAt,
    ActivityAction Action,
    string? StudentName,
    string? ItemName,
    string? VolunteerName);

public sealed record DashboardStats(
    int CheckedIn,
    int ItemsLent,
    int ItemsAvailable,
    int ItemsMissing);

public sealed record ActiveSessionModel(
    int SessionId,
    string StudentName,
    DateTime CheckedInAt,
    IReadOnlyList<LoanedItemModel> Items);

public sealed record LoanedItemModel(
    int ItemId,
    string Name,
    ItemType Type,
    DateTime LoanedAt);

public enum ItemStatus
{
    Available,
    Lent,
    Missing,
    Inactive
}

public sealed record ItemStatusModel(
    int Id,
    string Name,
    ItemType Type,
    ItemStatus Status,
    string? LentTo,
    DateTime? LentSince);