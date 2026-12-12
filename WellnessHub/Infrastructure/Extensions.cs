using System.Globalization;
using System.Security.Claims;
using System.Text;
using WellnessHub.Database.Enums;

namespace WellnessHub.Infrastructure;

/// <summary>Numele claim-urilor proprii salvate in cookie-ul de autentificare.</summary>
public static class AppClaims
{
    public const string AccountId = "wh:account";
    public const string ProfileId = "wh:profile";
}

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetAccountId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue(AppClaims.AccountId), out var id) ? id : null;

    public static Guid? GetProfileId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue(AppClaims.ProfileId), out var id) ? id : null;
}

/// <summary>Normalizare text pentru cautare (fara diacritice, litere mici): "Măr" == "mar".</summary>
public static class TextNormalizer
{
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}

/// <summary>Etichete in limba romana pentru enumerari (afisate in interfata).</summary>
public static class DisplayExtensions
{
    public static string ToDisplay(this Sex sex) => sex == Sex.Male ? "Masculin" : "Feminin";

    public static string ToDisplay(this ActivityLevel level) => level switch
    {
        ActivityLevel.Sedentary => "Sedentar (fără sport)",
        ActivityLevel.Light => "Ușor activ (1-3 zile sport)",
        ActivityLevel.Moderate => "Moderat (3-5 zile sport)",
        ActivityLevel.Active => "Foarte activ (6-7 zile sport)",
        ActivityLevel.VeryActive => "Extrem de activ (muncă fizică + sport)",
        _ => level.ToString()
    };

    public static string ToDisplay(this GoalType goal) => goal switch
    {
        GoalType.Lose => "Slăbire",
        GoalType.Maintain => "Menținere",
        GoalType.Gain => "Creștere în masă",
        _ => goal.ToString()
    };

    public static string ToDisplay(this BmrFormula formula) => formula switch
    {
        BmrFormula.MifflinStJeor => "Mifflin-St Jeor (recomandat)",
        BmrFormula.HarrisBenedict => "Harris-Benedict (revizuit)",
        BmrFormula.KatchMcArdle => "Katch-McArdle (necesită % grăsime)",
        _ => formula.ToString()
    };

    public static string ToDisplay(this MealType meal) => meal switch
    {
        MealType.Breakfast => "Mic dejun",
        MealType.Lunch => "Prânz",
        MealType.Dinner => "Cină",
        MealType.Snack => "Gustări",
        _ => meal.ToString()
    };

    public static string Icon(this MealType meal) => meal switch
    {
        MealType.Breakfast => "bi-sunrise",
        MealType.Lunch => "bi-sun",
        MealType.Dinner => "bi-moon-stars",
        _ => "bi-cup-straw"
    };

    public static string Icon(this NotificationType type) => type switch
    {
        NotificationType.Success => "bi-check-circle-fill text-success",
        NotificationType.Warning => "bi-exclamation-triangle-fill text-warning",
        NotificationType.Achievement => "bi-trophy-fill text-warning",
        _ => "bi-info-circle-fill text-info"
    };

    public static string MoodLabel(int? mood) => mood switch
    {
        1 => "1/5 - Foarte slabă",
        2 => "2/5 - Slabă",
        3 => "3/5 - Neutră",
        4 => "4/5 - Bună",
        5 => "5/5 - Excelentă",
        _ => "—"
    };

    public static string ToRoDate(this DateOnly date) =>
        date.ToString("dddd, dd.MM.yyyy", CultureInfo.GetCultureInfo("ro-RO"));

    public static string ToEuDate(this DateOnly date) =>
        date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    public static string ToShortRo(this DateOnly date) =>
        date.ToString("dd.MM", CultureInfo.GetCultureInfo("ro-RO"));

    public static string Initials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "?",
            1 => parts[0][..1].ToUpperInvariant(),
            _ => (parts[0][..1] + parts[^1][..1]).ToUpperInvariant()
        };
    }
}
