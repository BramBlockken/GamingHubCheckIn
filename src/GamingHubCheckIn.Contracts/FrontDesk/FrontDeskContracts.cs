namespace GamingHubCheckIn.Contracts.FrontDesk;

/// <summary>Bestaande student (<see cref="StudentId"/>) óf een nieuwe naam (<see cref="FullName"/>).</summary>
public sealed record CheckInRequest(int? StudentId, string? FullName);

public sealed record CheckInResponse(int SessionId);

/// <param name="ReturnAll">Al het materiaal is teruggebracht: eerst alles terugnemen.</param>
/// <param name="Force">Uitchecken met openstaand materiaal; dat telt dan als vermist.</param>
public sealed record CheckOutRequest(bool ReturnAll = false, bool Force = false);

public sealed record LendItemRequest(int ItemId);
