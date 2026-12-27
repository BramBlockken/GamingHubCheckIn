using GamingHubCheckIn.Domain.Shifts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamingHubCheckIn.Infrastructure.Persistence.Configurations;

public sealed class VolunteerShiftConfiguration : IEntityTypeConfiguration<VolunteerShift>
{
    public void Configure(EntityTypeBuilder<VolunteerShift> builder)
    {
        builder.ToTable("VolunteerShifts");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.VolunteerName)
            .HasMaxLength(VolunteerShift.MaxNameLength)
            .IsRequired();

        builder.HasIndex(s => s.EndedAt);

        builder.Ignore(s => s.IsActive);
    }
}
