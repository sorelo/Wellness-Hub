using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WellnessHub.Database.Entities;

namespace WellnessHub.Database;

/// <summary>
/// Contextul bazei de date (acelasi principiu ca WebAppDatabaseContext din laborator):
/// configurarile entitatilor sunt citite automat din clasele IEntityTypeConfiguration din assembly.
/// </summary>
public class WellnessDbContext(DbContextOptions<WellnessDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<MealEntry> MealEntries => Set<MealEntry>();
    public DbSet<ExerciseEntry> ExerciseEntries => Set<ExerciseEntry>();
    public DbSet<WaterEntry> WaterEntries => Set<WaterEntry>();
    public DbSet<WeightEntry> WeightEntries => Set<WeightEntry>();
    public DbSet<WellnessEntry> WellnessEntries => Set<WellnessEntry>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
