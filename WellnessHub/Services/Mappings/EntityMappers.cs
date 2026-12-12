using WellnessHub.Database.Entities;
using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Mappings;

/// <summary>Metode de mapare între entitățile din baza de date și DTO-urile expuse către UI.</summary>
public static class EntityMappers
{
    public static AccountDto ToDto(this Account a) => new(a.Id, a.Email, a.DisplayName, a.CreatedAt);

    public static ProfileDto ToDto(this Profile p) => new(
        p.Id, p.AccountId, p.Name, p.Email, p.BirthDate, p.Sex, p.HeightCm, p.WeightKg,
        p.BodyFatPercent, p.ActivityLevel, p.Goal, p.WeeklyRateKg, p.TargetWeightKg,
        p.Formula, p.ProteinPercent, p.CarbsPercent, p.FatPercent,
        p.CustomCalorieTarget, p.CustomWaterTargetMl, p.StepGoal,
        p.EmailNotifications, p.AvatarColor, p.CreatedAt);

    public static FoodDto ToDto(this Food f) => new(
        f.Id, f.Name, f.Category, f.Calories, f.Protein, f.Carbs, f.Fat, f.Fiber,
        f.ServingGrams, f.ServingName, f.IsCustom);

    public static ExerciseDto ToDto(this Exercise e) => new(
        e.Id, e.Name, e.Category, e.Met, e.IsCustom);

    public static MealEntryDto ToDto(this MealEntry m) => new(
        m.Id, m.ProfileId, m.FoodId, m.Food?.Name ?? string.Empty, m.Date, m.MealType,
        m.Grams, m.Calories, m.Protein, m.Carbs, m.Fat, m.Fiber, m.CreatedAt);

    public static ExerciseEntryDto ToDto(this ExerciseEntry e) => new(
        e.Id, e.ProfileId, e.ExerciseId, e.Exercise?.Name ?? string.Empty, e.Date,
        e.Minutes, e.CaloriesBurned, e.CreatedAt);

    public static WaterEntryDto ToDto(this WaterEntry w) => new(
        w.Id, w.ProfileId, w.Date, w.AmountMl, w.CreatedAt);

    public static WeightEntryDto ToDto(this WeightEntry w) => new(
        w.Id, w.ProfileId, w.Date, w.WeightKg, w.WaistCm, w.Note);

    public static WellnessEntryDto ToDto(this WellnessEntry w) => new(
        w.Id, w.ProfileId, w.Date, w.SleepHours, w.SleepQuality,
        w.Mood, w.Stress, w.Energy, w.Steps, w.Notes);

    public static NotificationDto ToDto(this Notification n) => new(
        n.Id, n.ProfileId, n.Title, n.Message, n.Type, n.IsRead, n.CreatedAt);

    public static void ApplyTo(this ProfileFormModel model, Profile p)
    {
        p.Name = model.Name.Trim();
        p.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        p.BirthDate = model.BirthDate;
        p.Sex = model.Sex;
        p.HeightCm = model.HeightCm;
        p.WeightKg = model.WeightKg;
        p.BodyFatPercent = model.BodyFatPercent;
        p.ActivityLevel = model.ActivityLevel;
        p.Goal = model.Goal;
        p.WeeklyRateKg = model.WeeklyRateKg;
        p.TargetWeightKg = model.TargetWeightKg;
        p.Formula = model.Formula;
        p.ProteinPercent = model.ProteinPercent;
        p.CarbsPercent = model.CarbsPercent;
        p.FatPercent = model.FatPercent;
        p.CustomCalorieTarget = model.CustomCalorieTarget;
        p.CustomWaterTargetMl = model.CustomWaterTargetMl;
        p.StepGoal = model.StepGoal;
        p.EmailNotifications = model.EmailNotifications;
        p.AvatarColor = model.AvatarColor;
    }

    public static void ApplyTo(this FoodFormModel model, Food f)
    {
        f.Name = model.Name.Trim();
        f.Category = model.Category.Trim();
        f.Calories = model.Calories;
        f.Protein = model.Protein;
        f.Carbs = model.Carbs;
        f.Fat = model.Fat;
        f.Fiber = model.Fiber;
        f.ServingGrams = model.ServingGrams;
        f.ServingName = string.IsNullOrWhiteSpace(model.ServingName) ? null : model.ServingName.Trim();
    }

    public static void ApplyTo(this ExerciseFormModel model, Exercise e)
    {
        e.Name = model.Name.Trim();
        e.Category = model.Category.Trim();
        e.Met = model.Met;
    }
}
