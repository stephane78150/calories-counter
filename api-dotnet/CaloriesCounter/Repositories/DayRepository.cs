using CaloriesCounter.Data;
using CaloriesCounter.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaloriesCounter.Repositories;

/// <summary>Stores days, with their intakes (which point to their foods), using EF Core, which maps the Day aggregate directly.</summary>
public class DayRepository(IDbContextFactory<AppDbContext> dbFactory) : IDayRepository
{
    /// <summary>The mapping of Day and Intake, called from the DbContext. Kept here, with the repository that uses it.</summary>
    public static void Configure(ModelBuilder modelBuilder)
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
            day.HasMany(d => d.Intakes).WithOne().HasForeignKey("Date").OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Intake>(intake =>
        {
            intake.ToTable("Intakes");
            intake.HasKey(i => i.Id);
            intake.Property(i => i.Unit).HasConversion(u => u.Symbol, symbol => Unit.Parse(symbol));
            intake.Property(i => i.Quantity).HasConversion(q => q.Value, value => new Quantity(value));
            intake.Property(i => i.Label).HasMaxLength(100);
            // Deleting a Food deletes its Intakes (ADR 0019).
            intake.HasOne(i => i.Food).WithMany().HasForeignKey(i => i.FoodId).OnDelete(DeleteBehavior.Cascade);
            intake.Ignore(i => i.Name);
            intake.Ignore(i => i.Values);
            // Only an off-list Intake has values of its own.
            intake.OwnsOne(i => i.OwnValues, values =>
            {
                values.Property(v => v.Calories).HasColumnName("Calories");
                values.Property(v => v.Protein).HasColumnName("Protein");
                values.Property(v => v.Carbs).HasColumnName("Carbs");
                values.Property(v => v.Fat).HasColumnName("Fat");
                values.Property(v => v.Fiber).HasColumnName("Fiber");
            });
        });
    }

    public async Task<Day?> Find(DateOnly date)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Days.Include(d => d.Intakes).ThenInclude(i => i.Food).FirstOrDefaultAsync(d => d.Date == date);
    }

    public async Task<List<Day>> ListAll()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Days.Include(d => d.Intakes).ThenInclude(i => i.Food).ToListAsync();
    }

    /// <summary>
    /// Writes the day row, adds the new intakes and deletes exactly the intakes the aggregate removed.
    /// Stored intakes that are not in the aggregate, such as intakes added from another tab, are left alone.
    /// All of it runs in one transaction.
    /// </summary>
    public async Task Save(Day day)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (day.RemovedIntakeIds.Count > 0)
            await db.Intakes
                .Where(i => EF.Property<DateOnly>(i, "Date") == day.Date && day.RemovedIntakeIds.Contains(i.Id))
                .ExecuteDeleteAsync();

        if (await db.Days.AnyAsync(d => d.Date == day.Date))
            db.Days.Update(day);
        else
            db.Days.Add(day);

        // Stored intakes are never rewritten: they are immutable once recorded. Only the new ones (Id 0) are inserted.
        foreach (var intake in day.Intakes.Where(i => i.Id != 0))
            db.Entry(intake).State = EntityState.Unchanged;

        // The foods are reference data that the intakes point to: they are never written from here.
        foreach (var food in day.Intakes.Select(i => i.Food).OfType<Food>())
            db.Entry(food).State = EntityState.Unchanged;

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
