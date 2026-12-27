using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.AppLogic.Tests.Fakes;

internal static class TestExtensions
{
    // In productie geeft de database de Id. In tests zetten we hem zelf via reflection.
    public static T WithId<T>(this T entity, int id) where T : Entity
    {
        typeof(Entity).GetProperty(nameof(Entity.Id))!.SetValue(entity, id);
        return entity;
    }
}