using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Sessions;

public static class SessionErrors
{
    public static readonly Error NotActive = new("Session.NotActive", "Deze sessie is al afgesloten.");
    public static readonly Error ItemNotAvailable = new("Session.ItemNotAvailable", "Dit item is niet beschikbaar.");
    public static readonly Error ItemNotLentInSession = new("Session.ItemNotLent", "Dit item is niet uitgeleend in deze sessie.");
    public static readonly Error OpenLoansRemaining = new("Session.OpenLoansRemaining", "Er zijn nog items uitgeleend.");
}