using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Domain.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamingHubCheckIn.Infrastructure.Persistence.Configurations;

public sealed class ActivityEntryConfiguration : IEntityTypeConfiguration<ActivityEntry>
{
    public void Configure(EntityTypeBuilder<ActivityEntry> builder)
    {
        builder.ToTable("ActivityEntries");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Action).HasConversion<string>().HasMaxLength(30);

        builder.HasIndex(a => a.OccurredAt);

        builder.HasOne<VolunteerShift>()
            .WithMany()
            .HasForeignKey(a => a.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        // Wordt een student later verwijderd (privacy), dan blijft de logregel bestaan zonder naam
        builder.HasOne<Student>()
            .WithMany()
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Item>()
            .WithMany()
            .HasForeignKey(a => a.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
