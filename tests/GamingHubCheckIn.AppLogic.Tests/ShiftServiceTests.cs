using GamingHubCheckIn.AppLogic.Shifts;
using GamingHubCheckIn.AppLogic.Tests.Fakes;
using GamingHubCheckIn.Domain.Shifts;
using Microsoft.Extensions.Time.Testing;

namespace GamingHubCheckIn.AppLogic.Tests;

public class ShiftServiceTests
{
    private readonly FakeShiftRepository _shifts = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 16, 14, 0, 0, TimeSpan.Zero));
    private readonly ShiftService _sut;

    public ShiftServiceTests()
    {
        _sut = new ShiftService(_shifts, new FakeUnitOfWork(), _time);
    }

    [Fact]
    public async Task Start_CreatesActiveShift()
    {
        var result = await _sut.StartAsync("  Bram Blockken ");

        Assert.True(result.IsSuccess);
        Assert.Equal("Bram Blockken", result.Value.VolunteerName);
        Assert.True(Assert.Single(_shifts.Shifts).IsActive);
    }

    [Fact]
    public async Task Start_EndsPreviousShift()
    {
        await _sut.StartAsync("Bram Blockken");
        _time.Advance(TimeSpan.FromHours(3));

        await _sut.StartAsync("An Janssens");

        Assert.False(_shifts.Shifts[0].IsActive);
        Assert.True(_shifts.Shifts[1].IsActive);
    }

    [Fact]
    public async Task Start_Fails_WithoutName()
    {
        var result = await _sut.StartAsync("   ");

        Assert.Equal(VolunteerShiftErrors.NameRequired, result.Error);
        Assert.Empty(_shifts.Shifts);
    }

    [Fact]
    public async Task End_Fails_WithoutActiveShift()
    {
        var result = await _sut.EndCurrentAsync();

        Assert.Equal(ShiftErrors.NoActiveShift, result.Error);
    }
}
