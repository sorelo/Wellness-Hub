using System.ComponentModel.DataAnnotations;
using WellnessHub.Models.Dtos;
using WellnessHub.Services.Calculations;

namespace WellnessHub.Models;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}

public class FoodFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Introduceți numele alimentului.")]
    [StringLength(150)]
    [Display(Name = "Nume")]
    public string Name { get; set; } = "";

    [Required] [StringLength(60)]
    [Display(Name = "Categorie")]
    public string Category { get; set; } = "Altele";

    [Range(0, 1000, ErrorMessage = "Între 0 și 1000 kcal / 100g.")]
    [Display(Name = "Calorii (kcal / 100g)")]
    public double Calories { get; set; }

    [Range(0, 100)] [Display(Name = "Proteine (g / 100g)")]
    public double Protein { get; set; }

    [Range(0, 100)] [Display(Name = "Carbohidrați (g / 100g)")]
    public double Carbs { get; set; }

    [Range(0, 100)] [Display(Name = "Grăsimi (g / 100g)")]
    public double Fat { get; set; }

    [Range(0, 100)] [Display(Name = "Fibre (g / 100g)")]
    public double Fiber { get; set; }

    [Range(1, 2000)] [Display(Name = "Porție uzuală (g)")]
    public double? ServingGrams { get; set; }

    [StringLength(60)] [Display(Name = "Nume porție (ex: 1 felie)")]
    public string? ServingName { get; set; }
}

public class FoodIndexModel
{
    public required PagedResult<FoodDto> Foods { get; init; }
    public required IReadOnlyList<string> Categories { get; init; }
    public string? Query { get; init; }
    public string? Category { get; init; }
    public bool OnlyCustom { get; init; }
    public string Sort { get; init; } = "name";
}

public class ExerciseFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Introduceți numele activității.")]
    [StringLength(150)]
    [Display(Name = "Nume")]
    public string Name { get; set; } = "";

    [Required] [StringLength(60)]
    [Display(Name = "Categorie")]
    public string Category { get; set; } = "Cardio";

    [Range(1, 25, ErrorMessage = "Valoarea MET trebuie să fie între 1 și 25.")]
    [Display(Name = "Valoare MET")]
    public double Met { get; set; } = 5;
}

public class WeightLogModel
{
    [DataType(DataType.Date)]
    [Display(Name = "Data")]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(30, 300, ErrorMessage = "Greutatea trebuie să fie între 30 și 300 kg.")]
    [Display(Name = "Greutate (kg)")]
    public double WeightKg { get; set; }

    [Range(40, 250)] [Display(Name = "Talie (cm)")]
    public double? WaistCm { get; set; }

    [StringLength(300)] [Display(Name = "Notă")]
    public string? Note { get; set; }
}

public class WellnessFormModel
{
    [DataType(DataType.Date)]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(0, 24, ErrorMessage = "Între 0 și 24 de ore.")] [Display(Name = "Ore de somn")]
    public double? SleepHours { get; set; }

    [Range(1, 5)] [Display(Name = "Calitatea somnului")]
    public int? SleepQuality { get; set; }

    [Range(1, 5)] [Display(Name = "Dispoziție")]
    public int? Mood { get; set; }

    [Range(1, 5)] [Display(Name = "Nivel de stres")]
    public int? Stress { get; set; }

    [Range(1, 5)] [Display(Name = "Energie")]
    public int? Energy { get; set; }

    [Range(0, 100000)] [Display(Name = "Pași")]
    public int? Steps { get; set; }

    [StringLength(2000)] [Display(Name = "Note / jurnal")]
    public string? Notes { get; set; }
}

public class ProgressModel
{
    public required ProfileDto Profile { get; init; }
    public required NutritionTargets Targets { get; init; }
    public required IReadOnlyList<WeightEntryDto> Weights { get; init; }
    public required IReadOnlyList<WellnessEntryDto> WellnessHistory { get; init; }
    public required WeightLogModel NewWeight { get; init; }
    public required WellnessFormModel Wellness { get; init; }
    public double? StartWeight => Weights.Count > 0 ? Weights[0].WeightKg : null;
    public double? CurrentWeight => Weights.Count > 0 ? Weights[^1].WeightKg : null;
}

public record DailyStat(
    DateOnly Date, double Calories, double Burned, double Protein, double Carbs, double Fat,
    int WaterMl, double? SleepHours, int? Mood, int? Steps, double? WeightKg, int MealCount);

public record TopFood(string Name, int Count, double Calories);

public class StatisticsModel
{
    public required ProfileDto Profile { get; init; }
    public required NutritionTargets Targets { get; init; }
    public required int Days { get; init; }
    public required IReadOnlyList<DailyStat> Series { get; init; }
    public required IReadOnlyList<TopFood> TopFoods { get; init; }
    public required IReadOnlyDictionary<string, double> CaloriesByMeal { get; init; }
    public required int Streak { get; init; }

    public IEnumerable<DailyStat> LoggedDays => Series.Where(s => s.MealCount > 0);
    public double AvgCalories => LoggedDays.Select(s => s.Calories).DefaultIfEmpty(0).Average();
    public double AvgProtein => LoggedDays.Select(s => s.Protein).DefaultIfEmpty(0).Average();
    public double AvgCarbs => LoggedDays.Select(s => s.Carbs).DefaultIfEmpty(0).Average();
    public double AvgFat => LoggedDays.Select(s => s.Fat).DefaultIfEmpty(0).Average();
    public double AvgBurned => Series.Select(s => s.Burned).DefaultIfEmpty(0).Average();
    public double AvgWater => Series.Select(s => (double)s.WaterMl).DefaultIfEmpty(0).Average();
    public double? AvgSleep => Series.Where(s => s.SleepHours.HasValue).Select(s => s.SleepHours!.Value).DefaultIfEmpty().Average() is var v && v > 0 ? v : null;
    public double? AvgMood => Series.Where(s => s.Mood.HasValue).Select(s => (double)s.Mood!.Value).DefaultIfEmpty().Average() is var v && v > 0 ? v : null;
    public int AdherencePercent
    {
        get
        {
            var logged = LoggedDays.ToList();
            if (logged.Count == 0) return 0;
            var ok = logged.Count(d => Math.Abs(d.Calories - Targets.CalorieTarget) <= Targets.CalorieTarget * 0.1);
            return (int)Math.Round(ok * 100.0 / logged.Count);
        }
    }
}

public class ReportModel
{
    public required ProfileDto Profile { get; init; }
    public required string Period { get; init; }
    public required DateOnly From { get; init; }
    public required DateOnly To { get; init; }
    public required string Subject { get; init; }
    public required string Html { get; init; }
    public required string PlainText { get; init; }
}
