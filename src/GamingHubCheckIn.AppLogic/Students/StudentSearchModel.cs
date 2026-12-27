namespace GamingHubCheckIn.AppLogic.Students;

public sealed record StudentSearchModel(
    int Id,
    string FullName,
    DateTime LastSeenAt,
    bool IsCheckedIn);
