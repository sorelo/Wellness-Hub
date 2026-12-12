using WellnessHub.Database.Enums;
using WellnessHub.Models.Dtos;
using WellnessHub.Services.Calculations;
using Xunit;

namespace WellnessHub.Tests;

public class NutritionCalculatorTests
{
    private static NutritionCalculator CreateCalculator() => new(
        new BmrStrategyFactory([
            new MifflinStJeorStrategy(),
            new HarrisBenedictStrategy(),
            new KatchMcArdleStrategy()
        ]));

    private static ProfileDto SampleProfile(
        Sex sex = Sex.Male,
        GoalType goal = GoalType.Maintain,
        double weight = 75,
        double height = 178,
        int? customCalories = null) =>
        new(
            Guid.NewGuid(), Guid.NewGuid(), "Test", null,
            new DateOnly(2000, 1, 1), sex, height, weight, null,
            ActivityLevel.Moderate, goal, 0.5, 70, BmrFormula.MifflinStJeor,
            30, 45, 25, customCalories, null, 8000, false, "#10b981", DateTime.UtcNow);

    [Fact]
    public void Calculate_AppliesGoalAdjustment_AndMacros()
    {
        var calc = CreateCalculator();
        var refDate = new DateOnly(2026, 6, 1);

        var maintain = calc.Calculate(SampleProfile(goal: GoalType.Maintain), refDate);
        var lose = calc.Calculate(SampleProfile(goal: GoalType.Lose), refDate);
        var gain = calc.Calculate(SampleProfile(goal: GoalType.Gain), refDate);

        Assert.True(lose.CalorieTarget < maintain.CalorieTarget);
        Assert.True(gain.CalorieTarget > maintain.CalorieTarget);
        Assert.Equal(Math.Round(75 * 35 / 50.0) * 50, maintain.WaterMl);
        Assert.True(maintain.ProteinG > 0 && maintain.CarbsG > 0 && maintain.FatG > 0);
    }

    [Fact]
    public void Calculate_EnforcesMinimumCalorieSafetyFloor()
    {
        var calc = CreateCalculator();
        var tinyFemale = SampleProfile(sex: Sex.Female, goal: GoalType.Lose, weight: 45, height: 150) with
        {
            ActivityLevel = ActivityLevel.Sedentary,
            WeeklyRateKg = 1.0
        };

        var targets = calc.Calculate(tinyFemale, new DateOnly(2026, 6, 1));
        Assert.Equal(1200, targets.CalorieTarget);
    }

    [Fact]
    public void Calculate_UsesCustomCalorieTarget_WhenSet()
    {
        var calc = CreateCalculator();
        var targets = calc.Calculate(SampleProfile(customCalories: 2345), new DateOnly(2026, 6, 1));

        Assert.True(targets.IsCustomCalorieTarget);
        Assert.Equal(2345, targets.CalorieTarget);
    }

    [Fact]
    public void ExerciseCalories_ComputesMetFormula()
    {
        var calc = CreateCalculator();
        // MET 8.0 * 75 kg * 0.5h = 300 kcal
        Assert.Equal(300, calc.ExerciseCalories(8.0, 75, 30));
    }
}
