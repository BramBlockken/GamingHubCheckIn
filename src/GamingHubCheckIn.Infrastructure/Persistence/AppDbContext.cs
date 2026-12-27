using GamingHubCheckIn.AppLogic.Abstractions;
using GamingHubCheckIn.Domain.Activity;
using GamingHubCheckIn.Domain.Items;
using GamingHubCheckIn.Domain.Sessions;
using GamingHubCheckIn.Domain.Shifts;
using GamingHubCheckIn.Domain.Students;
using GamingHubCheckIn.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace GamingHubCheckIn.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<VolunteerShift> VolunteerShifts => Set<VolunteerShift>();
    public DbSet<ActivityEntry> ActivityEntries => Set<ActivityEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }
}