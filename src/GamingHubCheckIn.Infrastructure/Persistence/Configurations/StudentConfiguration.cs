using GamingHubCheckIn.Domain.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamingHubCheckIn.Infrastructure.Persistence.Configurations;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);

        // Namen zijn niet uniek (twee keer "Jan Peeters" kan), dus geen unieke index
        builder.Property(s => s.FullName)
            .HasMaxLength(Student.MaxNameLength)
            .IsRequired();
        builder.HasIndex(s => s.FullName);

        builder.HasIndex(s => s.LastSeenAt);
    }
}
