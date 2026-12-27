using GamingHubCheckIn.Infrastructure.Persistence;

namespace GamingHubCheckIn.Api.Demo;

/// <summary>Herkent een bezoeker aan een cookie en kiest zijn eigen databank.</summary>
public sealed class DemoMiddleware(RequestDelegate next, DemoDatabases databases)
{
    private const string CookieName = "gaminghub-demo";

    public async Task InvokeAsync(HttpContext context, IDatabaseLocation location)
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex";

        // De cookie wordt al bij de pagina zelf gezet, nog voor de eerste vraag aan de API
        if (!Guid.TryParseExact(context.Request.Cookies[CookieName], "N", out var visitor))
        {
            visitor = Guid.NewGuid();
            context.Response.Cookies.Append(CookieName, visitor.ToString("N"), new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                IsEssential = true
            });
        }

        if (context.Request.Path.StartsWithSegments("/api"))
        {
            if (HttpMethods.IsPost(context.Request.Method) && context.Request.Path == "/api/demo/reset")
            {
                databases.Delete(visitor);
                context.Response.StatusCode = StatusCodes.Status204NoContent;
                return;
            }

            ((DemoDatabaseLocation)location).ConnectionString =
                await databases.GetOrCreateAsync(visitor, context.RequestAborted);
        }

        await next(context);
    }
}
