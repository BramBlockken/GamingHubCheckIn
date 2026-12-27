using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Repositories;

internal sealed class ItemRepository : IItemRepository
{
    private readonly AppDbContext _context;

    public ItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Item?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Items.FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public void Add(Item item)
    {
        _context.Items.Add(item);
    }
}
