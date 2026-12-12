using WellnessHub.Database.Entities;
using WellnessHub.Database.Enums;
using WellnessHub.Models;
using WellnessHub.Models.Dtos;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;
using WellnessHub.Services.Events;
using WellnessHub.Services.Mappings;

namespace WellnessHub.Services.Implementations;

/// <summary>Operațiile jurnalului zilnic: mese, sport și hidratare.</summary>
public class DiaryService(
    IMealEntryRepository mealRepo,
    IExerciseEntryRepository exerciseRepo,
    IWaterEntryRepository waterRepo,
    IWellnessEntryRepository wellnessRepo,
    IFoodRepository foodRepo,
    IExerciseRepository exerciseCatalogRepo,
    IFoodQueryService foodQuery,
    IExerciseQueryService exerciseQuery,
    INutritionCalculator calculator,
    IWellnessEventPublisher events)
    : IDiaryQueryService, IMealLogService, IExerciseLogService, IWaterLogService
{
    public async Task<DiaryDayModel> GetDayAsync(ProfileDto profile, DateOnly date)
    {
        var meals = (await mealRepo.GetByDateAsync(profile.Id, date)).Select(m => m.ToDto()).ToList();
        var exercises = (await exerciseRepo.GetByDateAsync(profile.Id, date)).Select(e => e.ToDto()).ToList();
        var water = (await waterRepo.GetByDateAsync(profile.Id, date)).Select(w => w.ToDto()).ToList();
        var wellness = (await wellnessRepo.GetByDateAsync(profile.Id, date))?.ToDto();

        var groups = Enum.GetValues<MealType>()
            .Select(t =>
            {
                var entries = meals.Where(m => m.MealType == t).ToList();
                return new MealGroup(t, entries, NutrientTotals.Sum(entries));
            }).ToList();

        return new DiaryDayModel
        {
            Profile = profile,
            Date = date,
            Targets = calculator.Calculate(profile, date),
            MealGroups = groups,
            Exercises = exercises,
            WaterEntries = water,
            Totals = NutrientTotals.Sum(meals),
            Wellness = wellness,
            FrequentFoods = await foodQuery.FrequentFoodsAsync(profile.Id, 8),
            AvailableExercises = await exerciseQuery.GetAllAsync(profile.AccountId)
        };
    }

    public async Task<MealEntryDto?> AddMealAsync(ProfileDto profile, AddMealModel model)
    {
        if (model.FoodId is not { } foodId) return null;
        var food = await foodRepo.GetByIdVisibleAsync(profile.AccountId, foodId);
        if (food is null) return null;

        var entry = new MealEntry
        {
            Id = Guid.NewGuid(),
            ProfileId = profile.Id,
            FoodId = food.Id,
            Date = model.Date,
            MealType = model.MealType,
            Grams = model.Grams
        };
        ApplyNutrients(entry, food, model.Grams);
        await mealRepo.AddAsync(entry);
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.MealLogged, profile, model.Date));
        entry.Food = food;
        return entry.ToDto();
    }

    public async Task<MealEntryDto> AddManualMealAsync(ProfileDto profile, AddManualMealModel model)
    {
        var factor = 100.0 / model.Grams;
        var food = new Food
        {
            Id = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Category = "Adăugate manual",
            Calories = Math.Round(model.Calories * factor, 1),
            Protein = Math.Round(model.Protein * factor, 1),
            Carbs = Math.Round(model.Carbs * factor, 1),
            Fat = Math.Round(model.Fat * factor, 1),
            ServingGrams = model.Grams,
            ServingName = "porția mea",
            CreatedByAccountId = profile.AccountId
        };
        await foodRepo.AddAsync(food);

        var entry = new MealEntry
        {
            Id = Guid.NewGuid(),
            ProfileId = profile.Id,
            FoodId = food.Id,
            Date = model.Date,
            MealType = model.MealType,
            Grams = model.Grams,
            Calories = model.Calories,
            Protein = model.Protein,
            Carbs = model.Carbs,
            Fat = model.Fat
        };
        await mealRepo.AddAsync(entry);
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.MealLogged, profile, model.Date));
        entry.Food = food;
        return entry.ToDto();
    }

    public async Task<bool> UpdateMealGramsAsync(Guid profileId, Guid entryId, double grams)
    {
        if (grams is <= 0 or > 5000) return false;
        var entry = await mealRepo.GetByIdAsync(profileId, entryId, includeFood: true);
        if (entry is null) return false;
        entry.Grams = grams;
        ApplyNutrients(entry, entry.Food, grams);
        await mealRepo.UpdateAsync(entry);
        return true;
    }

    public async Task<bool> DeleteMealAsync(Guid profileId, Guid entryId)
    {
        var entry = await mealRepo.GetByIdAsync(profileId, entryId);
        if (entry is null) return false;
        await mealRepo.DeleteAsync(entry);
        return true;
    }

    public async Task<ExerciseEntryDto?> AddExerciseAsync(ProfileDto profile, AddExerciseModel model)
    {
        if (model.ExerciseId is not { } exerciseId) return null;
        var exercise = await exerciseCatalogRepo.GetByIdVisibleAsync(profile.AccountId, exerciseId);
        if (exercise is null) return null;

        var entry = new ExerciseEntry
        {
            Id = Guid.NewGuid(),
            ProfileId = profile.Id,
            ExerciseId = exercise.Id,
            Date = model.Date,
            Minutes = model.Minutes,
            CaloriesBurned = calculator.ExerciseCalories(exercise.Met, profile.WeightKg, model.Minutes)
        };
        await exerciseRepo.AddAsync(entry);
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.ExerciseLogged, profile, model.Date));
        entry.Exercise = exercise;
        return entry.ToDto();
    }

    public async Task<bool> DeleteExerciseAsync(Guid profileId, Guid entryId)
    {
        var entry = await exerciseRepo.GetByIdAsync(profileId, entryId);
        if (entry is null) return false;
        await exerciseRepo.DeleteAsync(entry);
        return true;
    }

    public async Task AddWaterAsync(ProfileDto profile, DateOnly date, int amountMl)
    {
        if (amountMl is <= 0 or > 3000) return;
        await waterRepo.AddAsync(new WaterEntry { Id = Guid.NewGuid(), ProfileId = profile.Id, Date = date, AmountMl = amountMl });
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.WaterLogged, profile, date));
    }

    public async Task<bool> UndoLastWaterAsync(Guid profileId, DateOnly date)
    {
        var last = await waterRepo.GetLatestByDateAsync(profileId, date);
        if (last is null) return false;
        await waterRepo.DeleteAsync(last);
        return true;
    }

    public async Task<int> CopyMealsAsync(ProfileDto profile, CopyMealsModel model)
    {
        var source = await mealRepo.GetByDateAndMealAsync(profile.Id, model.FromDate, model.MealType);
        if (source.Count == 0) return 0;

        var copies = source.Select(m => new MealEntry
        {
            Id = Guid.NewGuid(),
            ProfileId = profile.Id,
            FoodId = m.FoodId,
            Date = model.ToDate,
            MealType = m.MealType,
            Grams = m.Grams,
            Calories = m.Calories,
            Protein = m.Protein,
            Carbs = m.Carbs,
            Fat = m.Fat,
            Fiber = m.Fiber
        }).ToList();

        await mealRepo.AddRangeAsync(copies);
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.MealLogged, profile, model.ToDate));
        return copies.Count;
    }

    private static void ApplyNutrients(MealEntry entry, Food food, double grams)
    {
        var factor = grams / 100.0;
        entry.Calories = Math.Round(food.Calories * factor, 1);
        entry.Protein = Math.Round(food.Protein * factor, 1);
        entry.Carbs = Math.Round(food.Carbs * factor, 1);
        entry.Fat = Math.Round(food.Fat * factor, 1);
        entry.Fiber = Math.Round(food.Fiber * factor, 1);
    }
}

/// <summary>Monitorizarea greutății și a jurnalului de stare (somn, dispoziție, stres, pași).</summary>
public class TrackingService(
    IWeightEntryRepository weightRepo,
    IWellnessEntryRepository wellnessRepo,
    IProfileRepository profileRepo,
    INutritionCalculator calculator,
    IWellnessEventPublisher events)
    : IProgressQueryService, IWeightTrackingService, IWellnessTrackingService
{
    public async Task<ProgressModel> GetProgressAsync(ProfileDto profile, DateOnly date)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var weights = (await weightRepo.GetFromDateAsync(profile.Id, today.AddDays(-90))).Select(w => w.ToDto()).ToList();
        var wellnessHistory = (await wellnessRepo.GetFromDateAsync(profile.Id, today.AddDays(-14))).Select(w => w.ToDto()).ToList();
        var existing = await wellnessRepo.GetByDateAsync(profile.Id, date);

        return new ProgressModel
        {
            Profile = profile,
            Targets = calculator.Calculate(profile, date),
            Weights = weights,
            WellnessHistory = wellnessHistory,
            NewWeight = new WeightLogModel { Date = date, WeightKg = profile.WeightKg },
            Wellness = existing is null
                ? new WellnessFormModel { Date = date }
                : new WellnessFormModel
                {
                    Date = date,
                    SleepHours = existing.SleepHours,
                    SleepQuality = existing.SleepQuality,
                    Mood = existing.Mood,
                    Stress = existing.Stress,
                    Energy = existing.Energy,
                    Steps = existing.Steps,
                    Notes = existing.Notes
                }
        };
    }

    public async Task LogWeightAsync(ProfileDto profile, WeightLogModel model)
    {
        var entry = await weightRepo.GetByDateAsync(profile.Id, model.Date);
        if (entry is null)
        {
            entry = new WeightEntry
            {
                Id = Guid.NewGuid(), ProfileId = profile.Id, Date = model.Date,
                WeightKg = model.WeightKg, WaistCm = model.WaistCm, Note = model.Note
            };
            await weightRepo.AddAsync(entry);
        }
        else
        {
            entry.WeightKg = model.WeightKg;
            entry.WaistCm = model.WaistCm;
            entry.Note = model.Note;
            await weightRepo.UpdateAsync(entry);
        }

        var latest = await weightRepo.GetLatestDateExcludingAsync(profile.Id, entry.Id);
        var updatedProfile = profile;
        if (latest is null || model.Date >= latest)
        {
            await profileRepo.UpdateWeightAsync(profile.Id, model.WeightKg);
            updatedProfile = profile with { WeightKg = model.WeightKg };
        }
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.WeightLogged, updatedProfile, model.Date));
    }

    public async Task<bool> DeleteWeightAsync(Guid profileId, Guid id)
    {
        var entry = await weightRepo.GetByIdAsync(profileId, id);
        if (entry is null) return false;
        await weightRepo.DeleteAsync(entry);
        return true;
    }

    public async Task SaveWellnessAsync(ProfileDto profile, WellnessFormModel model)
    {
        var entry = await wellnessRepo.GetByDateAsync(profile.Id, model.Date);
        if (entry is null)
        {
            entry = new WellnessEntry
            {
                Id = Guid.NewGuid(), ProfileId = profile.Id, Date = model.Date,
                SleepHours = model.SleepHours, SleepQuality = model.SleepQuality,
                Mood = model.Mood, Stress = model.Stress, Energy = model.Energy,
                Steps = model.Steps, Notes = model.Notes
            };
            await wellnessRepo.AddAsync(entry);
        }
        else
        {
            entry.SleepHours = model.SleepHours;
            entry.SleepQuality = model.SleepQuality;
            entry.Mood = model.Mood;
            entry.Stress = model.Stress;
            entry.Energy = model.Energy;
            entry.Steps = model.Steps;
            entry.Notes = model.Notes;
            await wellnessRepo.UpdateAsync(entry);
        }
        await events.PublishAsync(new WellnessEvent(WellnessEventKind.WellnessLogged, profile, model.Date));
    }

    public async Task<bool> DeleteWellnessAsync(Guid profileId, Guid id)
    {
        var entry = await wellnessRepo.GetByIdAsync(profileId, id);
        if (entry is null) return false;
        await wellnessRepo.DeleteAsync(entry);
        return true;
    }
}

public class NotificationService(INotificationRepository notificationRepo) : INotificationReader, INotificationWriter
{
    public async Task<IReadOnlyList<NotificationDto>> GetAsync(Guid profileId, int take = 50) =>
        (await notificationRepo.GetRecentAsync(profileId, take)).Select(n => n.ToDto()).ToList();

    public Task<int> CountUnreadAsync(Guid profileId) =>
        notificationRepo.CountUnreadAsync(profileId);

    public async Task<bool> CreateAsync(Guid profileId, string title, string message, NotificationType type, string? dedupKey = null)
    {
        if (dedupKey is not null && await notificationRepo.ExistsByDedupKeyAsync(profileId, dedupKey))
            return false;

        await notificationRepo.AddAsync(new Notification
        {
            Id = Guid.NewGuid(), ProfileId = profileId, Title = title, Message = message, Type = type, DedupKey = dedupKey
        });
        return true;
    }

    public Task MarkReadAsync(Guid profileId, Guid id) => notificationRepo.MarkReadAsync(profileId, id);
    public Task MarkAllReadAsync(Guid profileId) => notificationRepo.MarkAllReadAsync(profileId);
    public Task ClearAsync(Guid profileId) => notificationRepo.ClearAsync(profileId);
}
