using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.AppLogic.Dashboard;
using GamingHubCheckIn.AppLogic.History;
using GamingHubCheckIn.AppLogic.Students;
using GamingHubCheckIn.Infrastructure.Persistence;
using GamingHubCheckIn.Infrastructure.Queries;
using GamingHubCheckIn.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GamingHubCheckIn.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(configuration);
        services.AddScoped<IDatabaseLocation, ConfiguredDatabaseLocation>();
        services.AddDbContext<AppDbContext>((provider, options) =>
            options.UseSqlite(provider.GetRequiredService<IDatabaseLocation>().ConnectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IActivityRepository, ActivityRepository>();

        services.AddScoped<IDashboardQueries, DashboardQueries>();
        services.AddScoped<IStudentQueries, StudentQueries>();
        services.AddScoped<IHistoryQueries, HistoryQueries>();

        return services;
    }
}