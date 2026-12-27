using GamingHubCheckIn.Domain.Activity;

namespace GamingHubCheckIn.AppLogic.Abstractions;

public interface IActivityRepository
{
    void Add(ActivityEntry entry);
}
