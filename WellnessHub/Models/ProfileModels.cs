using System.ComponentModel.DataAnnotations;
using WellnessHub.Database.Enums;
using WellnessHub.Infrastructure;
using WellnessHub.Models.Dtos;
using WellnessHub.Services.Calculations;

namespace WellnessHub.Models;

/// <summary>Formular pentru crearea și editarea unui profil.</summary>
public class ProfileFormModel : IValidatableObject
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Introduceți numele profilului.")]
    [StringLength(100, ErrorMessage = "Maxim 100 de caractere.")]
    [Display(Name = "Nume")]
    public string Name { get; set; } = "";

    [EmailAddress(ErrorMessage = "Adresă de email invalidă.")]
    [Display(Name = "Email pentru notificări")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Introduceți data nașterii.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data nașterii")]
    public DateOnly BirthDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-25));

    [Display(Name = "Sex")]
    public Sex Sex { get; set; } = Sex.Male;

    [Range(100, 250, ErrorMessage = "Înălțimea trebuie să fie între 100 și 250 cm.")]
    [Display(Name = "Înălțime (cm)")]
    public double HeightCm { get; set; } = 175;

    [Range(30, 300, ErrorMessage = "Greutatea trebuie să fie între 30 și 300 kg.")]
    [Display(Name = "Greutate (kg)")]
    public double WeightKg { get; set; } = 70;

    [Range(3, 60, ErrorMessage = "Procentul de grăsime trebuie să fie între 3 și 60%.")]
    [Display(Name = "Grăsime corporală (%) - opțional")]
    public double? BodyFatPercent { get; set; }

    [Display(Name = "Nivel de activitate")]
    public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.Light;

    [Display(Name = "Obiectiv")]
    public GoalType Goal { get; set; } = GoalType.Maintain;

    [Range(0.1, 1.0, ErrorMessage = "Ritmul trebuie să fie între 0.1 și 1 kg / săptămână.")]
    [Display(Name = "Ritm (kg / săptămână)")]
    public double WeeklyRateKg { get; set; } = 0.5;

    [Range(30, 300, ErrorMessage = "Greutatea țintă trebuie să fie între 30 și 300 kg.")]
    [Display(Name = "Greutate țintă (kg)")]
    public double? TargetWeightKg { get; set; }

    [Display(Name = "Formula de calcul BMR")]
    public BmrFormula Formula { get; set; } = BmrFormula.MifflinStJeor;

    [Range(10, 60)] [Display(Name = "Proteine (%)")]
    public int ProteinPercent { get; set; } = 25;

    [Range(5, 75)] [Display(Name = "Carbohidrați (%)")]
    public int CarbsPercent { get; set; } = 50;

    [Range(10, 70)] [Display(Name = "Grăsimi (%)")]
    public int FatPercent { get; set; } = 25;

    [Range(800, 6000, ErrorMessage = "Ținta trebuie să fie între 800 și 6000 kcal.")]
    [Display(Name = "Țintă calorică manuală (opțional)")]
    public int? CustomCalorieTarget { get; set; }

    [Range(500, 6000, ErrorMessage = "Ținta trebuie să fie între 500 și 6000 ml.")]
    [Display(Name = "Țintă apă manuală (ml, opțional)")]
    public int? CustomWaterTargetMl { get; set; }

    [Range(1000, 50000)]
    [Display(Name = "Obiectiv pași / zi")]
    public int StepGoal { get; set; } = 8000;

    [Display(Name = "Primește notificări pe email")]
    public bool EmailNotifications { get; set; } = false;

    [MustBeTrue(ErrorMessage = "Este necesar consimțământul explicit pentru prelucrarea datelor de sănătate (Art. 9 GDPR).")]
    [Display(Name = "Îmi exprim consimțământul explicit pentru prelucrarea datelor fizice și de sănătate în vederea calculării țintelor nutriționale.")]
    public bool HealthDataConsent { get; set; }

    [Display(Name = "Culoare avatar")]
    public string AvatarColor { get; set; } = "#10b981";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ProteinPercent + CarbsPercent + FatPercent != 100)
            yield return new ValidationResult(
                $"Suma procentelor de macronutrienți trebuie să fie 100% (acum este {ProteinPercent + CarbsPercent + FatPercent}%).",
                [nameof(ProteinPercent), nameof(CarbsPercent), nameof(FatPercent)]);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - BirthDate.Year;
        if (BirthDate > today.AddYears(-age)) age--;
        if (age < 10 || age > 110)
            yield return new ValidationResult("Vârsta trebuie să fie între 10 și 110 ani.", [nameof(BirthDate)]);

        if (EmailNotifications && string.IsNullOrWhiteSpace(Email))
            yield return new ValidationResult("Pentru notificări pe email este necesară o adresă de email.", [nameof(Email)]);
    }

    public static ProfileFormModel FromDto(ProfileDto p) => new()
    {
        Id = p.Id, Name = p.Name, Email = p.Email, BirthDate = p.BirthDate, Sex = p.Sex,
        HeightCm = p.HeightCm, WeightKg = p.WeightKg, BodyFatPercent = p.BodyFatPercent,
        ActivityLevel = p.ActivityLevel, Goal = p.Goal, WeeklyRateKg = p.WeeklyRateKg,
        TargetWeightKg = p.TargetWeightKg, Formula = p.Formula, ProteinPercent = p.ProteinPercent,
        CarbsPercent = p.CarbsPercent, FatPercent = p.FatPercent, CustomCalorieTarget = p.CustomCalorieTarget,
        CustomWaterTargetMl = p.CustomWaterTargetMl, StepGoal = p.StepGoal,
        EmailNotifications = p.EmailNotifications, AvatarColor = p.AvatarColor,
        HealthDataConsent = true
    };
}

/// <summary>Card de profil afișat în pagina de selecție.</summary>
public record ProfileCardModel(ProfileDto Profile, NutritionTargets Targets, bool IsActive, int LoggedDays);
