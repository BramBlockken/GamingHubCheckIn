using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Common;
using GamingHubCheckIn.Domain.Shifts;

namespace GamingHubCheckIn.AppLogic.Shifts;

public sealed class ShiftService
{
    private readonly IShiftRepository _shifts;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;

    public ShiftService(IShiftRepository shifts, IUnitOfWork unitOfWork, TimeProvider time)
    {
        _shifts = shifts;
        _unitOfWork = unitOfWork;
        _time = time;
    }

    /// <summary>
    /// Start een nieuwe dienst. Is er nog een dienst actief (bv. bij een wissel van vrijwilliger),
    /// dan wordt die eerst afgesloten.
    /// </summary>
    public async Task<Result<ShiftModel>> StartAsync(string? volunteerName, CancellationToken ct = default)
    {
        var now = _time.GetUtcNow().UtcDateTime;

        var created = VolunteerShift.Start(volunteerName, now);
        if (created.IsFailure)
            return Result.Failure<ShiftModel>(created.Error);

        var current = await _shifts.GetActiveAsync(ct);
        current?.End(now);

        var shift = created.Value;
        _shifts.Add(shift);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(new ShiftModel(shift.Id, shift.VolunteerName, shift.StartedAt));
    }

    public async Task<Result> EndCurrentAsync(CancellationToken ct = default)
    {
        var current = await _shifts.GetActiveAsync(ct);
        if (current is null)
            return Result.Failure(ShiftErrors.NoActiveShift);

        current.End(_time.GetUtcNow().UtcDateTime);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
