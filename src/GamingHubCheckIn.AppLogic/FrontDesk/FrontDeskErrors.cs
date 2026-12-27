using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.AppLogic.FrontDesk;

public static class FrontDeskErrors
{
    public static readonly Error StudentNotFound = new("Student.NotFound", "Deze student bestaat niet.");
    public static readonly Error SessionNotFound = new("Session.NotFound", "Deze sessie bestaat niet.");
    public static readonly Error ItemNotFound = new("Item.NotFound", "Dit item bestaat niet.");

    public static readonly Error InvalidCheckIn = new(
        "CheckIn.Invalid", "Kies een bestaande student of vul een nieuwe naam in, niet allebei.");

    public static readonly Error AlreadyCheckedIn = new("CheckIn.AlreadyCheckedIn", "Deze student is al ingecheckt.");
    public static readonly Error ItemAlreadyLent = new("Item.AlreadyLent", "Dit item is al uitgeleend.");
    public static readonly Error ItemNotLent = new("Item.NotLent", "Dit item is niet uitgeleend.");
}
