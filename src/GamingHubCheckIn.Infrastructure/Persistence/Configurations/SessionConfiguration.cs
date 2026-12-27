using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Domain.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamingHubCheckIn.Infrastructure.Persistence.Configurations;

public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.HasKey(s => s.Id);

        // Verwijzingen naar andere aggregates: alleen via Id, zonder navigation property
        builder.HasOne<Student>()
            .WithMany()
            .HasForeignKey(s => s.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Een student kan maar één open sessie hebben
        builder.HasIndex(s => s.StudentId)
            .IsUnique()
            .HasFilter("CheckedOutAt IS NULL");

        // Leningen via het private veld _loans
        builder.HasMany(s => s.Loans)
            .WithOne()
            .HasForeignKey(l => l.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(s => s.Loans)
            .HasField("_loans")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(s => s.IsActive);
        builder.Ignore(s => s.OpenLoans);
    }
}