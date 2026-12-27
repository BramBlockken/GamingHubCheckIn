using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.AppLogic.Shifts;

public static class ShiftErrors
{
    public static readonly Error NoActiveShift = new(
        "Shift.NoActiveShift",
        "Er is geen vrijwilliger aangemeld. Start eerst een dienst op het dashboard.");
}
