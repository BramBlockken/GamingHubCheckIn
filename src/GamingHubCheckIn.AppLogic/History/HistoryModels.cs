using GamingHubCheckIn.Domain.Items;

namespace GamingHubCheckIn.AppLogic.History;

/// <param name="From">Begin van de periode (UTC, inclusief).</param>
/// <param name="To">Einde van de periode (UTC, exclusief).</param>
/// <param name="ShiftId">Alleen wat gebeurde tijdens deze permanentie.</param>
/// <param name="Search">Zoekt in de naam van de student en van het item.</param>
public sealed record HistoryFilter(DateTime From, DateTime To, int? ShiftId, string? Search);

public enum LoanStatus
{
    Open,
    Returned,
    Missing
}

/// <summary>Eén uitlening: wie had wat, van wanneer tot wanneer, en welke vrijwilliger het uitgaf en terugnam.</summary>
public sealed record LoanHistoryModel(
    int LoanId,
    string ItemName,
    ItemType ItemType,
    string StudentName,
    DateTime LoanedAt,
    DateTime? ReturnedAt,
    LoanStatus Status,
    string? LentBy,
    string? ReturnedTo);

/// <summary>Een permanentie (dienst) met een samenvatting van wat er gebeurde.</summary>
public sealed record ShiftSummaryModel(
    int Id,
    string VolunteerName,
    DateTime StartedAt,
    DateTime? EndedAt,
    int ActionCount,
    int LoanCount);
