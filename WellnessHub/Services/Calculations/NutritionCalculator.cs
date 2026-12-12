using WellnessHub.Database.Enums;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Calculations;

/// <summary>Țintele zilnice calculate pentru un profil.</summary>
public record NutritionTargets(
    double Bmr,
    double ActivityMultiplier,
    double Tdee,
    int CalorieTarget,
    bool IsCustomCalorieTarget,
    int ProteinG,
    int CarbsG,
    int FatG,
    int FiberG,
    int WaterMl,
    double Bmi,
    string BmiCategory,
    string BmiColor,
    double IdealWeightMin,
    double IdealWeightMax,
    int? WeeksToTarget);

public interface INutritionCalculator
{
    NutritionTargets Calculate(ProfileDto profile, DateOnly? date = null);
    double ActivityMultiplier(ActivityLevel level);
    double ExerciseCalories(double met, double weightKg, int minutes);
}

public class NutritionCalculator(IBmrStrategyFactory strategyFactory) : INutritionCalculator
{
    private const double KcalPerKgFat = 7700;

    public double ActivityMultiplier(ActivityLevel level) => level switch
    {
        ActivityLevel.Sedentary => 1.2,
        ActivityLevel.Light => 1.375,
        ActivityLevel.Moderate => 1.55,
        ActivityLevel.Active => 1.725,
        ActivityLevel.VeryActive => 1.9,
        _ => 1.2
    };

    public double ExerciseCalories(double met, double weightKg, int minutes) =>
        Math.Round(met * weightKg * minutes / 60.0, 0);

    public NutritionTargets Calculate(ProfileDto profile, DateOnly? date = null)
    {
        var day = date ?? DateOnly.FromDateTime(DateTime.Today);
        var metrics = new BodyMetrics(profile.Sex, profile.AgeAt(day), profile.WeightKg, profile.HeightCm, profile.BodyFatPercent);

        var bmr = strategyFactory.Get(profile.Formula).Calculate(metrics);
        var multiplier = ActivityMultiplier(profile.ActivityLevel);
        var tdee = bmr * multiplier;

        var dailyDelta = profile.WeeklyRateKg * KcalPerKgFat / 7.0;
        var target = profile.Goal switch
        {
            GoalType.Lose => tdee - dailyDelta,
            GoalType.Gain => tdee + dailyDelta,
            _ => tdee
        };
        var minimum = profile.Sex == Sex.Male ? 1500 : 1200;
        var calorieTarget = (int)Math.Round(Math.Max(target, minimum) / 10) * 10;
        var isCustom = profile.CustomCalorieTarget is > 0;
        if (isCustom) calorieTarget = profile.CustomCalorieTarget!.Value;

        var protein = (int)Math.Round(calorieTarget * profile.ProteinPercent / 100.0 / 4);
        var carbs = (int)Math.Round(calorieTarget * profile.CarbsPercent / 100.0 / 4);
        var fat = (int)Math.Round(calorieTarget * profile.FatPercent / 100.0 / 9);
        var fiber = (int)Math.Round(calorieTarget / 1000.0 * 14);

        var water = profile.CustomWaterTargetMl is > 0
            ? profile.CustomWaterTargetMl.Value
            : (int)(Math.Round(profile.WeightKg * 35 / 50) * 50);

        var heightM = profile.HeightCm / 100.0;
        var bmi = heightM > 0 ? profile.WeightKg / (heightM * heightM) : 0;
        var (category, color) = bmi switch
        {
            < 18.5 => ("Subponderal", "#3b82f6"),
            < 25 => ("Greutate normală", "#10b981"),
            < 30 => ("Supraponderal", "#f59e0b"),
            < 35 => ("Obezitate grad I", "#f97316"),
            _ => ("Obezitate grad II+", "#ef4444")
        };

        int? weeks = null;
        if (profile.TargetWeightKg is { } tw && profile.WeeklyRateKg > 0 && profile.Goal != GoalType.Maintain)
        {
            var diff = Math.Abs(profile.WeightKg - tw);
            weeks = (int)Math.Ceiling(diff / profile.WeeklyRateKg);
        }

        return new NutritionTargets(
            Math.Round(bmr), multiplier, Math.Round(tdee), calorieTarget, isCustom,
            protein, carbs, fat, fiber, water,
            Math.Round(bmi, 1), category, color,
            Math.Round(18.5 * heightM * heightM, 1), Math.Round(24.9 * heightM * heightM, 1),
            weeks);
    }
}
