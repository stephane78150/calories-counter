using CaloriesCounter.Data;
using CaloriesCounter.Domain;
using Microsoft.EntityFrameworkCore;

namespace CaloriesCounter.Repositories;

/// <summary>Stores the reference foods in the database (ADR 0018), using EF Core.</summary>
public class FoodRepository(IDbContextFactory<AppDbContext> dbFactory) : IFoodRepository
{
    /// <summary>The mapping of Food, called from the DbContext. Kept here, with the repository that uses it.</summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Food>(food =>
        {
            food.ToTable("Foods");
            food.HasKey(f => f.Id);
            food.Property(f => f.Name).HasMaxLength(100);
            food.HasIndex(f => f.Name).IsUnique();
            food.Property(f => f.Unit).HasConversion(u => u.Symbol, symbol => Unit.Parse(symbol)).HasMaxLength(10);
            food.Property(f => f.DefaultQuantity).HasConversion(q => q.Value, value => new Quantity(value)).HasPrecision(12, 2);
            food.Property(f => f.Image).HasMaxLength(100);
            food.Ignore(f => f.HasImage);
            food.OwnsOne(f => f.Values, values =>
            {
                values.Property(v => v.Calories).HasColumnName("Calories");
                values.Property(v => v.Protein).HasColumnName("Protein");
                values.Property(v => v.Carbs).HasColumnName("Carbs");
                values.Property(v => v.Fat).HasColumnName("Fat");
                values.Property(v => v.Fiber).HasColumnName("Fiber");
            });
        });
    }

    public async Task<List<Food>> ListAll()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var foods = await db.Foods.ToListAsync();
        // Ordered here, not by the database, so that accents and case do not change the order.
        return foods.OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public async Task Add(Food food)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Foods.Add(food);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Another request added the same name between the check and the insert: the unique index refuses it.
            throw new InvalidValueException("Un aliment porte déjà ce nom.");
        }
    }

    public async Task Update(Food food)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Foods.Update(food);
        await db.SaveChangesAsync();
    }

    public async Task<bool> Delete(string name)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Foods.Where(f => f.Name == name).ExecuteDeleteAsync() > 0;
    }

    public async Task<Food?> Find(string name)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Foods.FirstOrDefaultAsync(f => f.Name == name);
    }
}
