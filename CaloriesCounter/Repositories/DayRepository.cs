using CaloriesCounter.Data;
using CaloriesCounter.Domain;
using Microsoft.EntityFrameworkCore;

namespace CaloriesCounter.Repositories;

/// <summary>Stores days with EF Core, which maps the Day aggregate directly.</summary>
public class DayRepository(IDbContextFactory<AppDbContext> dbFactory) : IDayRepository
{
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
