using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.AppLogic.Shifts;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Common;
using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Domain.Students;

namespace GamingHubCheckIn.AppLogic.FrontDesk;

/// <summary>
/// Alles wat een vrijwilliger aan de balie doet: inchecken, uitchecken, uitlenen en terugnemen.
/// Elke actie vereist een actieve dienst en wordt gelogd met de vrijwilliger van dienst.
/// </summary>
public sealed class FrontDeskService
{
    private readonly IStudentRepository _students;
    private readonly ISessionRepository _sessions;
    private readonly IItemRepository _items;
    private readonly IShiftRepository _shifts;
    private readonly IActivityRepository _activity;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;

    public FrontDeskService(
        IStudentRepository students,
        ISessionRepository sessions,
        IItemRepository items,
        IShiftRepository shifts,
        IActivityRepository activity,
        IUnitOfWork unitOfWork,
        TimeProvider time)
    {
        _students = students;
        _sessions = sessions;
        _items = items;
        _shifts = shifts;
        _activity = activity;
        _unitOfWork = unitOfWork;
        _time = time;
    }

    private DateTime Now => _time.GetUtcNow().UtcDateTime;

    // ---------- Inchecken ----------

    /// <summary>
    /// Checkt een bestaande student in (<paramref name="studentId"/>), of maakt een nieuwe student aan
    /// met <paramref name="newStudentName"/> en checkt die meteen in. Geeft het Id van de sessie terug.
    /// </summary>
    public async Task<Result<int>> CheckInAsync(int? studentId, string? newStudentName, CancellationToken ct = default)
    {
        var shift = await _shifts.GetActiveAsync(ct);
        if (shift is null)
            return Result.Failure<int>(ShiftErrors.NoActiveShift);

        var isExisting = studentId.HasValue;
        var isNew = !string.IsNullOrWhiteSpace(newStudentName);
        if (isExisting == isNew)
            return Result.Failure<int>(FrontDeskErrors.InvalidCheckIn);

        var now = Now;
        Student student;

        if (isExisting)
        {
            var existing = await _students.GetByIdAsync(studentId!.Value, ct);
            if (existing is null)
                return Result.Failure<int>(FrontDeskErrors.StudentNotFound);

            if (await _sessions.GetActiveByStudentIdAsync(existing.Id, ct) is not null)
                return Result.Failure<int>(FrontDeskErrors.AlreadyCheckedIn);

            student = existing;
        }
        else
        {
            var registered = Student.Register(newStudentName, now);
            if (registered.IsFailure)
                return Result.Failure<int>(registered.Error);

            student = registered.Value;
            _students.Add(student);

            // Opslaan zodat de student een Id krijgt; de sessie en het log hebben dat nodig
            await _unitOfWork.SaveChangesAsync(ct);
            Log(shift, ActivityAction.StudentRegistered, now, student.Id);
        }

        var session = Session.Start(student.Id, now);
        _sessions.Add(session);
        student.MarkSeen(now);
        Log(shift, ActivityAction.CheckedIn, now, student.Id);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(session.Id);
    }

    // ---------- Uitchecken ----------

    /// <summary>
    /// Checkt uit. Zie <see cref="CheckOutMode"/> voor wat er met nog uitgeleend materiaal gebeurt.
    /// </summary>
    public async Task<Result> CheckOutAsync(int sessionId, CheckOutMode mode, CancellationToken ct = default)
    {
        var shift = await _shifts.GetActiveAsync(ct);
        if (shift is null)
            return Result.Failure(ShiftErrors.NoActiveShift);

        var session = await _sessions.GetByIdAsync(sessionId, ct);
        if (session is null)
            return Result.Failure(FrontDeskErrors.SessionNotFound);

        var now = Now;

        if (mode == CheckOutMode.ReturnAll)
        {
            // ToList: we wijzigen de leningen terwijl we erover lopen
            foreach (var loan in session.OpenLoans.ToList())
            {
                var returned = session.ReturnItem(loan.ItemId, now);
                if (returned.IsFailure)
                    return returned;

                Log(shift, ActivityAction.ItemReturned, now, session.StudentId, loan.ItemId);
            }
        }

        // Geforceerd heeft alleen zin als er nog iets openstaat
        var result = mode == CheckOutMode.Force && session.OpenLoans.Any()
            ? session.ForceCheckOut(now)
            : session.CheckOut(now);
        if (result.IsFailure)
            return result;

        var action = session.WasForcedCheckOut ? ActivityAction.ForcedCheckOut : ActivityAction.CheckedOut;
        Log(shift, action, now, session.StudentId);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ---------- Uitlenen ----------

    public async Task<Result> LendItemAsync(int sessionId, int itemId, CancellationToken ct = default)
    {
        var shift = await _shifts.GetActiveAsync(ct);
        if (shift is null)
            return Result.Failure(ShiftErrors.NoActiveShift);

        var session = await _sessions.GetByIdAsync(sessionId, ct);
        if (session is null)
            return Result.Failure(FrontDeskErrors.SessionNotFound);

        var item = await _items.GetByIdAsync(itemId, ct);
        if (item is null)
            return Result.Failure(FrontDeskErrors.ItemNotFound);

        // Een item kan maar bij één student tegelijk zijn (de database bewaakt dit ook)
        if (await _sessions.GetSessionWithOpenLoanForItemAsync(itemId, ct) is not null)
            return Result.Failure(FrontDeskErrors.ItemAlreadyLent);

        var now = Now;
        var lent = session.LendItem(item, now);
        if (lent.IsFailure)
            return lent;

        Log(shift, ActivityAction.ItemLent, now, session.StudentId, item.Id);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ---------- Terugnemen ----------

    /// <summary>Neemt een item terug, ook als de sessie al (geforceerd) afgesloten was.</summary>
    public async Task<Result> ReturnItemAsync(int itemId, CancellationToken ct = default)
    {
        var shift = await _shifts.GetActiveAsync(ct);
        if (shift is null)
            return Result.Failure(ShiftErrors.NoActiveShift);

        var session = await _sessions.GetSessionWithOpenLoanForItemAsync(itemId, ct);
        if (session is null)
            return Result.Failure(FrontDeskErrors.ItemNotLent);

        var now = Now;
        var returned = session.ReturnItem(itemId, now);
        if (returned.IsFailure)
            return returned;

        Log(shift, ActivityAction.ItemReturned, now, session.StudentId, itemId);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private void Log(VolunteerShift shift, ActivityAction action, DateTime now, int? studentId = null, int? itemId = null) =>
        _activity.Add(ActivityEntry.Record(now, shift.Id, action, studentId, itemId));
}
