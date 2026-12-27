using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamingHubCheckIn.Infrastructure.Persistence.Configurations;

public sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasOne<Item>()
            .WithMany()
            .HasForeignKey(l => l.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Een item kan maar één keer tegelijk uitgeleend zijn
        builder.HasIndex(l => l.ItemId)
            .IsUnique()
            .HasFilter("ReturnedAt IS NULL");

        builder.Ignore(l => l.IsOpen);
    }
}