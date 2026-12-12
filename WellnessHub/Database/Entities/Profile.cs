using WellnessHub.Database.Enums;

namespace WellnessHub.Database.Entities;

/// <summary>
/// Profilul unei persoane monitorizate (echivalentul clasei "Utilizator" din Java):
/// date fizice, nivel de activitate, obiectiv si adresa de email pentru notificari.
/// </summary>
public class Profile
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? Email { get; set; }
    public DateOnly BirthDate { get; set; }
    public Sex Sex { get; set; }
    public double HeightCm { get; set; }
    public double WeightKg { get; set; }
    public double? BodyFatPercent { get; set; }
    public ActivityLevel ActivityLevel { get; set; }
    public GoalType Goal { get; set; } = GoalType.Maintain;
    /// <summary>Ritmul dorit de slabire / crestere (kg pe saptamana).</summary>
    public double WeeklyRateKg { get; set; } = 0.5;
    public double? TargetWeightKg { get; set; }
    public BmrFormula Formula { get; set; } = BmrFormula.MifflinStJeor;

    /// <summary>Distributia macronutrientilor (procente din calorii). Suma = 100.</summary>
    public int ProteinPercent { get; set; } = 25;
    public int CarbsPercent { get; set; } = 50;
    public int FatPercent { get; set; } = 25;

    /// <summary>Daca este setata, inlocuieste tinta calculata automat.</summary>
    public int? CustomCalorieTarget { get; set; }
    public int? CustomWaterTargetMl { get; set; }
    public int StepGoal { get; set; } = 8000;

    public bool EmailNotifications { get; set; } = true;
    public string AvatarColor { get; set; } = "#10b981";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MealEntry> Meals { get; set; } = [];
    public ICollection<ExerciseEntry> Exercises { get; set; } = [];
    public ICollection<WaterEntry> WaterEntries { get; set; } = [];
    public ICollection<WeightEntry> WeightEntries { get; set; } = [];
    public ICollection<WellnessEntry> WellnessEntries { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];

    public int AgeAt(DateOnly date)
    {
        var age = date.Year - BirthDate.Year;
        if (BirthDate > date.AddYears(-age)) age--;
        return age;
    }
}
