using GamingHubCheckIn.Domain.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GamingHubCheckIn.Infrastructure.Persistence;

public static class DevelopmentSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync(ct);
        await AddItemsAsync(db, ct);
    }

    /// <summary>Het materiaal van de hub, als er nog niets in de database staat.</summary>
    internal static async Task AddItemsAsync(AppDbContext db, CancellationToken ct)
    {
        if (!await db.Items.AnyAsync(ct))
        {
            db.Items.AddRange(CreateSet("Headset", ItemType.Headset, 8));
            db.Items.AddRange(CreateSet("Muis", ItemType.Mouse, 8));
            db.Items.AddRange(CreateSet("Keyboard", ItemType.Keyboard, 8));
            db.Items.AddRange(CreateSet("Controller", ItemType.Controller, 4));
            await db.SaveChangesAsync(ct);
        }
    }

    // "Headset 01", "Headset 02", ...
    private static IEnumerable<Item> CreateSet(string name, ItemType type, int count) =>
        Enumerable.Range(1, count).Select(i => Item.Create($"{name} {i:00}", type).Value);
}
