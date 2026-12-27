using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Items;

public sealed class Item : Entity
{
    public string Name { get; private set; } = string.Empty;
    public ItemType Type { get; private set; }
    public bool IsActive { get; private set; }

    private Item() { }

    public static Result<Item> Create(string name, ItemType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Item>(new Error("Item.NameRequired", "Naam is verplicht."));

        return Result.Success(new Item { Name = name.Trim(), Type = type, IsActive = true });
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
