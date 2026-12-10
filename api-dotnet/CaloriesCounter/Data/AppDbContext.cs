using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CaloriesCounter.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Intake> Intakes => Set<Intake>();
    public DbSet<Day> Days => Set<Day>();
    public DbSet<Food> Foods => Set<Food>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HavePrecision(12, 2);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        DayRepository.Configure(modelBuilder);
        FoodRepository.Configure(modelBuilder);
    }
}
