using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WellnessHub.Database.Entities;
using WellnessHub.Database.Enums;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;

namespace WellnessHub.Database;

/// <summary>
/// Populeaza baza de date la prima pornire cu:
///  - catalogul de alimente (SeedData/foods.csv) si exercitii (SeedData/exercises.csv);
///  - un cont demonstrativ (demo@wellnesshub.ro / Demo123!) cu doua profiluri si istoric pe 14 zile.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WellnessDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        var foodService = scope.ServiceProvider.GetRequiredService<IFoodCommandService>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Account>>();
        var calculator = scope.ServiceProvider.GetRequiredService<INutritionCalculator>();

        await db.Database.EnsureCreatedAsync();

        if (!await db.Foods.AnyAsync())
        {
            var foodsPath = Path.Combine(env.ContentRootPath, "SeedData", "foods.csv");
            if (File.Exists(foodsPath))
            {
                await using var stream = File.OpenRead(foodsPath);
                await foodService.ImportCsvAsync(null, stream);
            }
        }

        if (!await db.Exercises.AnyAsync())
        {
            var exPath = Path.Combine(env.ContentRootPath, "SeedData", "exercises.csv");
            if (File.Exists(exPath))
            {
                foreach (var raw in await File.ReadAllLinesAsync(exPath, Encoding.UTF8))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith('#')) continue;
                    var parts = line.Split(';').Select(p => p.Trim()).ToArray();
                    if (parts.Length >= 3 && double.TryParse(parts[2].Replace(',', '.'),
                            NumberStyles.Float, CultureInfo.InvariantCulture, out var met))
                    {
                        db.Exercises.Add(new Exercise
                        {
                            Id = Guid.NewGuid(), Name = parts[0], Category = parts[1], Met = met
                        });
                    }
                }
                await db.SaveChangesAsync();
            }
        }

        if (!await db.Accounts.AnyAsync())
        {
            await SeedDemoAccountAsync(db, hasher, calculator);
        }
    }

    private static async Task SeedDemoAccountAsync(WellnessDbContext db, IPasswordHasher<Account> hasher,
        INutritionCalculator calculator)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            Email = "demo@wellnesshub.ro",
            DisplayName = "Familia Popescu"
        };
        account.PasswordHash = hasher.HashPassword(account, "Demo123!");
        db.Accounts.Add(account);

        var today = DateOnly.FromDateTime(DateTime.Today);

        var alex = new Profile
        {
            Id = Guid.NewGuid(), AccountId = account.Id, Name = "Alex Popescu",
            Email = "alex@wellnesshub.ro", BirthDate = today.AddYears(-24), Sex = Sex.Male,
            HeightCm = 178, WeightKg = 78.2, ActivityLevel = ActivityLevel.Moderate,
            Goal = GoalType.Lose, WeeklyRateKg = 0.5, TargetWeightKg = 74.0,
            Formula = BmrFormula.MifflinStJeor, ProteinPercent = 30, CarbsPercent = 45, FatPercent = 25,
            StepGoal = 9000, AvatarColor = "#10b981"
        };

        var maria = new Profile
        {
            Id = Guid.NewGuid(), AccountId = account.Id, Name = "Maria Popescu",
            Email = "maria@wellnesshub.ro", BirthDate = today.AddYears(-22), Sex = Sex.Female,
            HeightCm = 166, WeightKg = 59.5, ActivityLevel = ActivityLevel.Light,
            Goal = GoalType.Maintain, WeeklyRateKg = 0.25, TargetWeightKg = 59.0,
            Formula = BmrFormula.MifflinStJeor, ProteinPercent = 25, CarbsPercent = 50, FatPercent = 25,
            StepGoal = 8000, AvatarColor = "#6366f1"
        };

        db.Profiles.AddRange(alex, maria);

        var foods = await db.Foods.ToListAsync();
        var exercises = await db.Exercises.ToListAsync();
        Food? FindFood(string part) => foods.FirstOrDefault(f => f.Name.Contains(part, StringComparison.OrdinalIgnoreCase));
        Exercise? FindEx(string part) => exercises.FirstOrDefault(e => e.Name.Contains(part, StringComparison.OrdinalIgnoreCase));

        var ovaz = FindFood("Fulgi de ovăz") ?? foods.FirstOrDefault();
        var banana = FindFood("Banană") ?? foods.FirstOrDefault();
        var ou = FindFood("Ou întreg") ?? foods.FirstOrDefault();
        var pui = FindFood("Piept de pui") ?? foods.FirstOrDefault();
        var orez = FindFood("Orez alb") ?? foods.FirstOrDefault();
        var salata = FindFood("Salată grecească") ?? foods.FirstOrDefault();
        var iaurt = FindFood("Iaurt grecesc 2%") ?? foods.FirstOrDefault();
        var somon = FindFood("Somon") ?? foods.FirstOrDefault();
        var migdale = FindFood("Migdale") ?? foods.FirstOrDefault();
        var alergare = FindEx("Alergare ușoară") ?? exercises.FirstOrDefault();
        var greutati = FindEx("Antrenament cu greutăți") ?? exercises.FirstOrDefault();
        var mers = FindEx("Mers alert") ?? exercises.FirstOrDefault();

        void AddMeal(Profile p, Food? f, DateOnly d, MealType mt, double grams)
        {
            if (f is null) return;
            var factor = grams / 100.0;
            db.MealEntries.Add(new MealEntry
            {
                Id = Guid.NewGuid(), ProfileId = p.Id, FoodId = f.Id, Date = d, MealType = mt, Grams = grams,
                Calories = Math.Round(f.Calories * factor, 1), Protein = Math.Round(f.Protein * factor, 1),
                Carbs = Math.Round(f.Carbs * factor, 1), Fat = Math.Round(f.Fat * factor, 1),
                Fiber = Math.Round(f.Fiber * factor, 1)
            });
        }

        // Populam ultimele 14 zile pentru Alex pentru grafice si serie
        var rng = new Random(2026);
        for (var i = 13; i >= 0; i--)
        {
            var d = today.AddDays(-i);
            var weight = Math.Round(79.6 - (13 - i) * 0.1 + (rng.NextDouble() - 0.5) * 0.2, 1);
            db.WeightEntries.Add(new WeightEntry { Id = Guid.NewGuid(), ProfileId = alex.Id, Date = d, WeightKg = weight });

            // Azi lasam doar micul dejun si pranzul ca utilizatorul sa poata adauga cina/gustari
            AddMeal(alex, ovaz, d, MealType.Breakfast, 60);
            AddMeal(alex, banana, d, MealType.Breakfast, 120);
            AddMeal(alex, pui, d, MealType.Lunch, 180 + rng.Next(-20, 30));
            AddMeal(alex, orez, d, MealType.Lunch, 150);

            if (i > 0)
            {
                AddMeal(alex, somon, d, MealType.Dinner, 150);
                AddMeal(alex, salata, d, MealType.Dinner, 200);
                AddMeal(alex, iaurt, d, MealType.Snack, 150);
                if (i % 2 == 0) AddMeal(alex, migdale, d, MealType.Snack, 25);
            }

            if (i % 2 == 0 && alergare is not null)
            {
                var mins = 30 + rng.Next(0, 15);
                db.ExerciseEntries.Add(new ExerciseEntry
                {
                    Id = Guid.NewGuid(), ProfileId = alex.Id, ExerciseId = alergare.Id, Date = d, Minutes = mins,
                    CaloriesBurned = calculator.ExerciseCalories(alergare.Met, weight, mins)
                });
            }
            else if (i % 3 == 0 && greutati is not null)
            {
                db.ExerciseEntries.Add(new ExerciseEntry
                {
                    Id = Guid.NewGuid(), ProfileId = alex.Id, ExerciseId = greutati.Id, Date = d, Minutes = 45,
                    CaloriesBurned = calculator.ExerciseCalories(greutati.Met, weight, 45)
                });
            }

            db.WaterEntries.Add(new WaterEntry { Id = Guid.NewGuid(), ProfileId = alex.Id, Date = d, AmountMl = i == 0 ? 1250 : 2000 + rng.Next(0, 4) * 250 });

            if (i > 0)
            {
                db.WellnessEntries.Add(new WellnessEntry
                {
                    Id = Guid.NewGuid(), ProfileId = alex.Id, Date = d,
                    SleepHours = Math.Round(6.8 + rng.NextDouble() * 1.6, 1),
                    SleepQuality = rng.Next(3, 6), Mood = rng.Next(3, 6),
                    Stress = rng.Next(1, 4), Energy = rng.Next(3, 6),
                    Steps = 6500 + rng.Next(0, 5000)
                });
            }
        }

        // Cateva intrari si pentru Maria
        db.WeightEntries.Add(new WeightEntry { Id = Guid.NewGuid(), ProfileId = maria.Id, Date = today.AddDays(-7), WeightKg = 59.8 });
        db.WeightEntries.Add(new WeightEntry { Id = Guid.NewGuid(), ProfileId = maria.Id, Date = today, WeightKg = 59.5 });
        AddMeal(maria, ou, today, MealType.Breakfast, 100);
        AddMeal(maria, iaurt, today, MealType.Breakfast, 150);
        if (mers is not null)
        {
            db.ExerciseEntries.Add(new ExerciseEntry
            {
                Id = Guid.NewGuid(), ProfileId = maria.Id, ExerciseId = mers.Id, Date = today, Minutes = 35,
                CaloriesBurned = calculator.ExerciseCalories(mers.Met, maria.WeightKg, 35)
            });
        }
        db.WaterEntries.Add(new WaterEntry { Id = Guid.NewGuid(), ProfileId = maria.Id, Date = today, AmountMl = 1000 });

        db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(), ProfileId = alex.Id, Title = "Bine ai venit în Wellness Hub!",
            Message = "Contul demonstrativ este pregătit cu 14 zile de date. Poți explora jurnalul, graficele sau poți crea un profil nou.",
            Type = NotificationType.Info
        });
        db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(), ProfileId = alex.Id, Title = "Serie de 7 zile",
            Message = "Ai completat jurnalul alimentar 7 zile la rând. Consecvența aduce rezultate!",
            Type = NotificationType.Achievement
        });

        await db.SaveChangesAsync();
    }
}
