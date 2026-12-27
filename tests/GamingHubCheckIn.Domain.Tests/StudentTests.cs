using GamingHubCheckIn.Domain.Students;

namespace GamingHubCheckIn.Domain.Tests;

public class StudentTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 14, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Register_SetsNameAndTimestamps()
    {
        var result = Student.Register("Jan Peeters", Now);

        Assert.True(result.IsSuccess);
        Assert.Equal("Jan Peeters", result.Value.FullName);
        Assert.Equal(Now, result.Value.RegisteredAt);
        Assert.Equal(Now, result.Value.LastSeenAt);
    }

    [Theory]
    [InlineData("  Jan   Peeters ", "Jan Peeters")]
    [InlineData("Anne-Marie  De Smet", "Anne-Marie De Smet")]
    public void Register_RemovesSuperfluousSpaces(string input, string expected)
    {
        var result = Student.Register(input, Now);

        Assert.Equal(expected, result.Value.FullName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Register_Fails_WithoutName(string? input)
    {
        var result = Student.Register(input, Now);

        Assert.Equal(StudentErrors.NameRequired, result.Error);
    }

    [Fact]
    public void Register_Fails_WhenNameIsTooLong()
    {
        var result = Student.Register(new string('a', Student.MaxNameLength + 1), Now);

        Assert.Equal(StudentErrors.NameTooLong, result.Error);
    }

    [Fact]
    public void MarkSeen_UpdatesLastSeenAt()
    {
        var student = Student.Register("Jan Peeters", Now).Value;
        var later = Now.AddDays(3);

        student.MarkSeen(later);

        Assert.Equal(later, student.LastSeenAt);
    }
}
