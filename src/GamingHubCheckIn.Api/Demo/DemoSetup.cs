using System.Threading.RateLimiting;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.AspNetCore.RateLimiting;

namespace GamingHubCheckIn.Api.Demo;

public static class DemoSetup
{
    /// <summary>Zet de demo klaar als Demo:Enabled aan staat. Anders verandert er niets aan de app.</summary>
    public static bool AddDemo(this WebApplicationBuilder builder)
    {
        var section = builder.Configuration.GetSection(DemoOptions.Section);
        var options = section.Get<DemoOptions>() ?? new DemoOptions();
        if (!options.Enabled)
            return false;

        builder.Services.Configure<DemoOptions>(section);
        builder.Services.AddScoped<IDatabaseLocation, DemoDatabaseLocation>();
        builder.Services.AddSingleton<DemoDatabases>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<DemoDatabases>());

        // De app verstuurt alleen korte namen, dus grote verzoeken zijn nooit nodig
        builder.WebHost.ConfigureKestrel(kestrel => kestrel.Limits.MaxRequestBodySize = 16 * 1024);

        builder.Services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                context.Request.Path.StartsWithSegments("/api")
                    ? RateLimitPartition.GetFixedWindowLimiter(ClientAddress(context), _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = options.RequestsPerMinute,
                        Window = TimeSpan.FromMinutes(1)
                    })
                    : RateLimitPartition.GetNoLimiter("pagina"));
        });

        return true;
    }

    public static void UseDemo(this WebApplication app)
    {
        app.UseRateLimiter();
        app.UseMiddleware<DemoMiddleware>();
    }

    // Achter Cloudflare komt elk verzoek van de tunnel; het echte adres staat in deze header
    private static string ClientAddress(HttpContext context) =>
        context.Request.Headers["CF-Connecting-IP"].FirstOrDefault()
        ?? context.Connection.RemoteIpAddress?.ToString()
        ?? "onbekend";
}
