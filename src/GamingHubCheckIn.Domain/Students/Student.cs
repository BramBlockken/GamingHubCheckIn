using GamingHubCheckIn.Domain.Common;

namespace GamingHubCheckIn.Domain.Students;

public sealed class Student : Entity
{
    public const int MaxNameLength = 100;

    /// <summary>De naam zoals die op de studentenkaart staat, ingevuld door de vrijwilliger.</summary>
    public string FullName { get; private set; } = string.Empty;
    public DateTime RegisteredAt { get; private set; }
    public DateTime LastSeenAt { get; private set; }

    private Student() { } // voor EF Core

    public static Result<Student> Register(string? fullName, DateTime now)
    {
        // "  jan   peeters " wordt "jan peeters": overbodige spaties weg
        var name = string.Join(' ', (fullName ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        if (name.Length == 0)
            return Result.Failure<Student>(StudentErrors.NameRequired);

        if (name.Length > MaxNameLength)
            return Result.Failure<Student>(StudentErrors.NameTooLong);

        return Result.Success(new Student
        {
            FullName = name,
            RegisteredAt = now,
            LastSeenAt = now
        });
    }

    public void MarkSeen(DateTime now) => LastSeenAt = now;
}
