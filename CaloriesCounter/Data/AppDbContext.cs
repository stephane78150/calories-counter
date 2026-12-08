using Microsoft.EntityFrameworkCore;

namespace CaloriesCounter.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Consommation> Consommations => Set<Consommation>();
    public DbSet<Journee> Journees => Set<Journee>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HavePrecision(12, 2);

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Journee>().HasKey(j => j.Date);
}
