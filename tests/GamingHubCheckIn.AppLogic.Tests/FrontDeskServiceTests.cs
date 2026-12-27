using GamingHubCheckIn.AppLogic.FrontDesk;
using GamingHubCheckIn.AppLogic.Shifts;
using GamingHubCheckIn.AppLogic.Tests.Fakes;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Domain.Students;
using Microsoft.Extensions.Time.Testing;

namespace GamingHubCheckIn.AppLogic.Tests;

public class FrontDeskServiceTests
{
    private readonly FakeStudentRepository _students = new();
    private readonly FakeSessionRepository _sessions = new();
    private readonly FakeItemRepository _items = new();
    private readonly FakeShiftRepository _shifts = new();
    private readonly FakeActivityRepository _activity = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 16, 14, 0, 0, TimeSpan.Zero));
    private readonly FrontDeskService _sut;

    public FrontDeskServiceTests()
    {
        _shifts.Add(VolunteerShift.Start("Bram Blockken", Now).Value);
        _items.Add(Item.Create("Headset 01", ItemType.Headset).Value);   // Id 1
        _items.Add(Item.Create("Muis 01", ItemType.Mouse).Value);        // Id 2

        _sut = new FrontDeskService(_students, _sessions, _items, _shifts, _activity, new FakeUnitOfWork(), _time);
    }

    private DateTime Now => _time.GetUtcNow().UtcDateTime;

    private Student AddStudent(string name = "Jan Peeters")
    {
        var student = Student.Register(name, Now).Value;
        _students.Add(student);
        return student;
    }

    private async Task<int> CheckInNewAsync(string name = "Jan Peeters") =>
        (await _sut.CheckInAsync(studentId: null, newStudentName: name)).Value;

    // ---------- Dienst ----------

    [Fact]
    public async Task EveryAction_Fails_WithoutActiveShift()
    {
        _shifts.Shifts.Single().End(Now);

        var checkIn = await _sut.CheckInAsync(null, "Jan Peeters");
        var lend = await _sut.LendItemAsync(1, 1);
        var giveBack = await _sut.ReturnItemAsync(1);

        Assert.Equal(ShiftErrors.NoActiveShift, checkIn.Error);
        Assert.Equal(ShiftErrors.NoActiveShift, lend.Error);
        Assert.Equal(ShiftErrors.NoActiveShift, giveBack.Error);
        Assert.Empty(_students.Students);
    }

    // ---------- Inchecken ----------

    [Fact]
    public async Task CheckIn_NewName_CreatesStudentAndSession()
    {
        var result = await _sut.CheckInAsync(null, "  Jan   Peeters ");

        Assert.True(result.IsSuccess);
        var student = Assert.Single(_students.Students);
        Assert.Equal("Jan Peeters", student.FullName);
        Assert.Equal(result.Value, Assert.Single(_sessions.Sessions).Id);
    }

    [Fact]
    public async Task CheckIn_ExistingStudent_StartsSession()
    {
        var student = AddStudent();

        var result = await _sut.CheckInAsync(student.Id, null);

        Assert.True(result.IsSuccess);
        Assert.Equal(student.Id, Assert.Single(_sessions.Sessions).StudentId);
    }

    [Fact]
    public async Task CheckIn_Fails_WhenAlreadyCheckedIn()
    {
        var student = AddStudent();
        await _sut.CheckInAsync(student.Id, null);

        var result = await _sut.CheckInAsync(student.Id, null);

        Assert.Equal(FrontDeskErrors.AlreadyCheckedIn, result.Error);
        Assert.Single(_sessions.Sessions);
    }

    [Theory]
    [InlineData(1, "Jan Peeters")]  // allebei
    [InlineData(null, "   ")]       // geen van beide
    public async Task CheckIn_Fails_WithoutExactlyOneChoice(int? studentId, string? name)
    {
        AddStudent();

        var result = await _sut.CheckInAsync(studentId, name);

        Assert.Equal(FrontDeskErrors.InvalidCheckIn, result.Error);
    }

    [Fact]
    public async Task CheckIn_Fails_ForUnknownStudent()
    {
        var result = await _sut.CheckInAsync(99, null);

        Assert.Equal(FrontDeskErrors.StudentNotFound, result.Error);
    }

    // ---------- Uitlenen en terugnemen ----------

    [Fact]
    public async Task LendItem_AddsOpenLoan()
    {
        var sessionId = await CheckInNewAsync();

        var result = await _sut.LendItemAsync(sessionId, itemId: 1);

        Assert.True(result.IsSuccess);
        Assert.Single(_sessions.Sessions.Single().OpenLoans);
    }

    [Fact]
    public async Task LendItem_Fails_WhenItemIsWithSomeoneElse()
    {
        var first = await CheckInNewAsync("Jan Peeters");
        var second = await CheckInNewAsync("An Janssens");
        await _sut.LendItemAsync(first, 1);

        var result = await _sut.LendItemAsync(second, 1);

        Assert.Equal(FrontDeskErrors.ItemAlreadyLent, result.Error);
    }

    [Fact]
    public async Task ReturnItem_ClosesLoan()
    {
        var sessionId = await CheckInNewAsync();
        await _sut.LendItemAsync(sessionId, 1);

        var result = await _sut.ReturnItemAsync(1);

        Assert.True(result.IsSuccess);
        Assert.Empty(_sessions.Sessions.Single().OpenLoans);
    }

    [Fact]
    public async Task ReturnItem_Fails_WhenNotLent()
    {
        var result = await _sut.ReturnItemAsync(1);

        Assert.Equal(FrontDeskErrors.ItemNotLent, result.Error);
    }

    // ---------- Uitchecken ----------

    [Fact]
    public async Task CheckOut_Fails_WithOpenLoans()
    {
        var sessionId = await CheckInNewAsync();
        await _sut.LendItemAsync(sessionId, 1);

        var result = await _sut.CheckOutAsync(sessionId, CheckOutMode.Normal);

        Assert.Equal(SessionErrors.OpenLoansRemaining, result.Error);
        Assert.True(_sessions.Sessions.Single().IsActive);
    }

    [Fact]
    public async Task ForcedCheckOut_KeepsLoanOpen_AsMissing()
    {
        var sessionId = await CheckInNewAsync();
        await _sut.LendItemAsync(sessionId, 1);

        var result = await _sut.CheckOutAsync(sessionId, CheckOutMode.Force);

        Assert.True(result.IsSuccess);
        var session = _sessions.Sessions.Single();
        Assert.True(session.WasForcedCheckOut);
        Assert.Single(session.OpenLoans);
    }

    [Fact]
    public async Task ForcedCheckOut_WithoutOpenLoans_IsNormalCheckOut()
    {
        var sessionId = await CheckInNewAsync();

        await _sut.CheckOutAsync(sessionId, CheckOutMode.Force);

        Assert.False(_sessions.Sessions.Single().WasForcedCheckOut);
        Assert.Equal(ActivityAction.CheckedOut, _activity.Entries.Last().Action);
    }

    [Fact]
    public async Task CheckOut_ReturnAll_ReturnsEverythingAndChecksOut()
    {
        var sessionId = await CheckInNewAsync();
        await _sut.LendItemAsync(sessionId, 1);
        await _sut.LendItemAsync(sessionId, 2);

        var result = await _sut.CheckOutAsync(sessionId, CheckOutMode.ReturnAll);

        Assert.True(result.IsSuccess);
        var session = _sessions.Sessions.Single();
        Assert.False(session.IsActive);
        Assert.False(session.WasForcedCheckOut);
        Assert.Empty(session.OpenLoans);
        Assert.Equal(2, _activity.Entries.Count(e => e.Action == ActivityAction.ItemReturned));
    }

    // ---------- Activiteitenlog ----------

    [Fact]
    public async Task EveryAction_IsLogged_WithTheShift()
    {
        var sessionId = await CheckInNewAsync();
        await _sut.LendItemAsync(sessionId, 1);
        await _sut.ReturnItemAsync(1);
        await _sut.CheckOutAsync(sessionId, CheckOutMode.Normal);

        Assert.Equal(
            new[]
            {
                ActivityAction.StudentRegistered,
                ActivityAction.CheckedIn,
                ActivityAction.ItemLent,
                ActivityAction.ItemReturned,
                ActivityAction.CheckedOut
            },
            _activity.Entries.Select(e => e.Action));
        Assert.All(_activity.Entries, e => Assert.Equal(1, e.ShiftId));
        Assert.All(_activity.Entries, e => Assert.Equal(1, e.StudentId));
    }
}
