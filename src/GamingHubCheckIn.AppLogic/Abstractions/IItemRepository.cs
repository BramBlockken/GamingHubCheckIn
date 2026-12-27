using GamingHubCheckIn.Domain.Items;

namespace GamingHubCheckIn.AppLogic.Abstractions;

public interface IItemRepository
{
    Task<Item?> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(Item item);
}
