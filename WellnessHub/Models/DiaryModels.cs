using System.ComponentModel.DataAnnotations;
using WellnessHub.Database.Enums;
using WellnessHub.Models.Dtos;
using WellnessHub.Services.Calculations;

namespace WellnessHub.Models;

public record NutrientTotals(double Calories, double Protein, double Carbs, double Fat, double Fiber)
{
    public static NutrientTotals Zero => new(0, 0, 0, 0, 0);

    public static NutrientTotals Sum(IEnumerable<MealEntryDto> meals)
    {
        var list = meals as ICollection<MealEntryDto> ?? meals.ToList();
        return new(list.Sum(m => m.Calories), list.Sum(m => m.Protein), list.Sum(m => m.Carbs),
            list.Sum(m => m.Fat), list.Sum(m => m.Fiber));
    }
}

public record MealGroup(MealType MealType, IReadOnlyList<MealEntryDto> Entries, NutrientTotals Totals);

/// <summary>Toate datele unei zile din jurnal.</summary>
public class DiaryDayModel
{
    public required ProfileDto Profile { get; init; }
    public required DateOnly Date { get; init; }
    public required NutritionTargets Targets { get; init; }
    public required IReadOnlyList<MealGroup> MealGroups { get; init; }
    public required IReadOnlyList<ExerciseEntryDto> Exercises { get; init; }
    public required IReadOnlyList<WaterEntryDto> WaterEntries { get; init; }
    public required NutrientTotals Totals { get; init; }
    public WellnessEntryDto? Wellness { get; init; }
    public IReadOnlyList<FoodDto> FrequentFoods { get; init; } = [];
    public IReadOnlyList<ExerciseDto> AvailableExercises { get; init; } = [];

    public double Burned => Exercises.Sum(e => e.CaloriesBurned);
    public int WaterMl => WaterEntries.Sum(w => w.AmountMl);
    public double Remaining => Targets.CalorieTarget - Totals.Calories + Burned;
    public double Net => Totals.Calories - Burned;
    public int CaloriePercent => Targets.CalorieTarget == 0 ? 0 : (int)Math.Round(Totals.Calories * 100 / (Targets.CalorieTarget + Burned));
    public int WaterPercent => Targets.WaterMl == 0 ? 0 : (int)Math.Round(WaterMl * 100.0 / Targets.WaterMl);
}

public class AddMealModel
{
    public DateOnly Date { get; set; }
    public MealType MealType { get; set; }

    [Required(ErrorMessage = "Selectați un aliment.")]
    public Guid? FoodId { get; set; }

    [Range(1, 5000, ErrorMessage = "Gramajul trebuie să fie între 1 și 5000 g.")]
    public double Grams { get; set; } = 100;
}

public class AddManualMealModel
{
    public DateOnly Date { get; set; }
    public MealType MealType { get; set; }

    [Required(ErrorMessage = "Introduceți numele produsului.")]
    [StringLength(150)]
    public string Name { get; set; } = "";

    [Range(1, 5000, ErrorMessage = "Gramajul trebuie să fie între 1 și 5000 g.")]
    public double Grams { get; set; } = 100;

    [Range(0, 10000, ErrorMessage = "Valoare invalidă.")]
    public double Calories { get; set; }
    [Range(0, 1000)] public double Protein { get; set; }
    [Range(0, 1000)] public double Carbs { get; set; }
    [Range(0, 1000)] public double Fat { get; set; }
}

public class AddExerciseModel
{
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Selectați o activitate.")]
    public Guid? ExerciseId { get; set; }

    [Range(1, 600, ErrorMessage = "Durata trebuie să fie între 1 și 600 minute.")]
    public int Minutes { get; set; } = 30;
}

public class CopyMealsModel
{
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public MealType? MealType { get; set; }
}

public class DashboardModel
{
    public required DiaryDayModel Today { get; init; }
    public required IReadOnlyList<DailyStat> Week { get; init; }
    public required int Streak { get; init; }
    public double? LatestWeight { get; init; }
    public double? WeightChange30Days { get; init; }
    public required IReadOnlyList<NotificationDto> RecentNotifications { get; init; }
    public required string Tip { get; init; }
    public required int WellnessScore { get; init; }
}
