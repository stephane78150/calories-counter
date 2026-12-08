using CaloriesCounter.Data;
using CaloriesCounter.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaloriesCounter.Repositories;

/// <summary>Stores days with EF Core, which maps the Day aggregate directly.</summary>
public class DayRepository(IDbContextFactory<AppDbContext> dbFactory) : IDayRepository
{
    /// <summary>The mapping of Day, called from the DbContext. Kept here, with the repository that uses it.</summary>
    public static void Configure(ModelBuilder modelBuilder) =>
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

    public async Task<Day?> Find(DateOnly date)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Days.FindAsync(date);
    }

    public async Task Save(Day day)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.Days.AnyAsync(d => d.Date == day.Date))
            db.Days.Update(day);
        else
            db.Days.Add(day);
        await db.SaveChangesAsync();
    }
}
