using CaloriesCounter.Domain;
using Microsoft.EntityFrameworkCore;

namespace CaloriesCounter.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Intake> Intakes => Set<Intake>();
    public DbSet<Day> Days => Set<Day>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HavePrecision(12, 2);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Day>(day =>
        {
            day.HasKey(d => d.Date);
            // Same columns as before the Day aggregate, so existing databases keep working.
            day.OwnsOne(d => d.Activity, activity =>
            {
                activity.Property(a => a.SwimmingMinutes).HasColumnName("SwimmingMinutes");
                activity.Property(a => a.Steps).HasColumnName("Steps");
            });
        });
    }
}
