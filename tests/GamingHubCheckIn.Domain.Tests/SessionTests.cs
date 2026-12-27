using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Sessions;

namespace GamingHubCheckIn.Domain.Tests;

public class SessionTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 14, 0, 0, DateTimeKind.Utc);

    private static Item CreateItem() =>
        Item.Create("Controller 01", ItemType.Controller).Value;

    [Fact]
    public void CheckOut_Fails_WhenItemsAreStillLent()
    {
        var session = Session.Start(studentId: 1, Now);
        session.LendItem(CreateItem(), Now);

        var result = session.CheckOut(Now.AddHours(1));

        Assert.True(result.IsFailure);
        Assert.Equal(SessionErrors.OpenLoansRemaining, result.Error);
        Assert.True(session.IsActive);
    }

    [Fact]
    public void CheckOut_Succeeds_AfterItemIsReturned()
    {
        var session = Session.Start(1, Now);
        var item = CreateItem();
        session.LendItem(item, Now);
        session.ReturnItem(item.Id, Now.AddMinutes(30));

        var result = session.CheckOut(Now.AddHours(1));

        Assert.True(result.IsSuccess);
        Assert.False(session.IsActive);
    }

    [Fact]
    public void ForceCheckOut_ClosesSession_ButKeepsLoanOpen()
    {
        var session = Session.Start(1, Now);
        session.LendItem(CreateItem(), Now);

        session.ForceCheckOut(Now.AddHours(1));

        Assert.False(session.IsActive);
        Assert.True(session.WasForcedCheckOut);
        Assert.Single(session.OpenLoans);
    }

    [Fact]
    public void LendItem_Fails_WhenSessionIsClosed()
    {
        var session = Session.Start(1, Now);
        session.CheckOut(Now);

        var result = session.LendItem(CreateItem(), Now);

        Assert.Equal(SessionErrors.NotActive, result.Error);
    }
}