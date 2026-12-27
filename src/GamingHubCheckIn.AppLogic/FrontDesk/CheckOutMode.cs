namespace GamingHubCheckIn.AppLogic.FrontDesk;

public enum CheckOutMode
{
    /// <summary>Gewoon uitchecken; lukt niet als er nog materiaal uitgeleend is.</summary>
    Normal,

    /// <summary>Al het materiaal is teruggebracht: eerst alles terugnemen, dan uitchecken.</summary>
    ReturnAll,

    /// <summary>Uitchecken terwijl er nog materiaal weg is; dat materiaal telt als vermist.</summary>
    Force
}
