using GamingHubCheckIn.AppLogic.FrontDesk;
using GamingHubCheckIn.AppLogic.Shifts;
using Microsoft.Extensions.DependencyInjection;

namespace GamingHubCheckIn.AppLogic;

public static class DependencyInjection
{
    public static IServiceCollection AddAppLogic(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<FrontDeskService>();
        services.AddScoped<ShiftService>();
        return services;
    }
}