using GamingHubCheckIn.AppLogic.Dashboard;

namespace GamingHubCheckIn.AppLogic.History;

public interface IHistoryQueries
{
    Task<IReadOnlyList<ShiftSummaryModel>> GetShiftsAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<IReadOnlyList<LoanHistoryModel>> GetLoansAsync(HistoryFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<ActivityModel>> GetActivityAsync(HistoryFilter filter, CancellationToken ct = default);
}
