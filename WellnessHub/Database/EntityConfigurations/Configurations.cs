using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WellnessHub.Database.Entities;

namespace WellnessHub.Database.EntityConfigurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Email).HasMaxLength(256).IsRequired();
        builder.HasIndex(e => e.Email).IsUnique();
        builder.Property(e => e.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(e => e.PasswordHash).IsRequired();
        builder.HasMany(e => e.Profiles).WithOne(e => e.Account)
            .HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(256);
        builder.Property(e => e.AvatarColor).HasMaxLength(16);
        builder.Property(e => e.Sex).HasConversion<string>().HasMaxLength(16);
        builder.Property(e => e.ActivityLevel).HasConversion<string>().HasMaxLength(32);
        builder.Property(e => e.Goal).HasConversion<string>().HasMaxLength(16);
        builder.Property(e => e.Formula).HasConversion<string>().HasMaxLength(32);

        // La stergerea unui profil se sterge tot istoricul lui
        builder.HasMany(e => e.Meals).WithOne(e => e.Profile).HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.Exercises).WithOne(e => e.Profile).HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.WaterEntries).WithOne(e => e.Profile).HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.WeightEntries).WithOne(e => e.Profile).HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.WellnessEntries).WithOne(e => e.Profile).HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.Notifications).WithOne(e => e.Profile).HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class FoodConfiguration : IEntityTypeConfiguration<Food>
{
    public void Configure(EntityTypeBuilder<Food> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        builder.Property(e => e.Category).HasMaxLength(60).IsRequired();
        builder.Property(e => e.ServingName).HasMaxLength(60);
        builder.Ignore(e => e.IsCustom);
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => e.Category);
    }
}

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        builder.Property(e => e.Category).HasMaxLength(60).IsRequired();
        builder.Ignore(e => e.IsCustom);
    }
}

public class MealEntryConfiguration : IEntityTypeConfiguration<MealEntry>
{
    public void Configure(EntityTypeBuilder<MealEntry> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.MealType).HasConversion<string>().HasMaxLength(16);
        builder.HasOne(e => e.Food).WithMany().HasForeignKey(e => e.FoodId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => new { e.ProfileId, e.Date });
    }
}

public class ExerciseEntryConfiguration : IEntityTypeConfiguration<ExerciseEntry>
{
    public void Configure(EntityTypeBuilder<ExerciseEntry> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.Exercise).WithMany().HasForeignKey(e => e.ExerciseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => new { e.ProfileId, e.Date });
    }
}

public class WaterEntryConfiguration : IEntityTypeConfiguration<WaterEntry>
{
    public void Configure(EntityTypeBuilder<WaterEntry> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => new { e.ProfileId, e.Date });
    }
}

public class WeightEntryConfiguration : IEntityTypeConfiguration<WeightEntry>
{
    public void Configure(EntityTypeBuilder<WeightEntry> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Note).HasMaxLength(300);
        builder.HasIndex(e => new { e.ProfileId, e.Date }).IsUnique();
    }
}

public class WellnessEntryConfiguration : IEntityTypeConfiguration<WellnessEntry>
{
    public void Configure(EntityTypeBuilder<WellnessEntry> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Notes).HasMaxLength(2000);
        builder.HasIndex(e => new { e.ProfileId, e.Date }).IsUnique();
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(150).IsRequired();
        builder.Property(e => e.Message).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(16);
        builder.Property(e => e.DedupKey).HasMaxLength(100);
        builder.HasIndex(e => new { e.ProfileId, e.IsRead });
    }
}
