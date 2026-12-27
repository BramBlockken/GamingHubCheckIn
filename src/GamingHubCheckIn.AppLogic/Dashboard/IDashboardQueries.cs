namespace GamingHubCheckIn.AppLogic.Dashboard;

public interface IDashboardQueries
{
    Task<DashboardOverview> GetOverviewAsync(CancellationToken ct = default);
}