using WellnessHub.Infrastructure;
using WellnessHub.Models;
using WellnessHub.Models.Dtos;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;
using WellnessHub.Services.Reports;

namespace WellnessHub.Services.Implementations;

/// <summary>Construiește și transmite rapoartele zilnice, săptămânale și lunare.</summary>
public class ReportService(IDiaryQueryService diary, IStatisticsService statistics, INutritionCalculator calculator,
    IEmailService email) : IReportService
{
    public async Task<ReportModel> BuildAsync(ProfileDto profile, string period, DateOnly today)
    {
        period = period is "week" or "month" ? period : "day";
        return period == "day" ? await BuildDailyAsync(profile, today) : await BuildRangeAsync(profile, period, today);
    }

    private async Task<ReportModel> BuildDailyAsync(ProfileDto profile, DateOnly today)
    {
        var day = await diary.GetDayAsync(profile, today);
        var t = day.Targets;
        var over = day.Totals.Calories > t.CalorieTarget + day.Burned;
        var subject = over ? $"ALERTĂ: Depășire limită - {profile.Name}" : $"Progresul zilei - {profile.Name}";

        var builder = new ReportBuilder()
            .WithAccent(profile.AvatarColor)
            .Title("Raport zilnic Wellness Hub", $"{profile.Name} · {today.ToRoDate()}")
            .Paragraph($"Salut, {profile.Name}! Iată cum a arătat ziua ta.")
            .Metrics(
                ("Consumat", $"{day.Totals.Calories:0} kcal", $"țintă {t.CalorieTarget}"),
                ("Ars prin sport", $"{day.Burned:0} kcal", null),
                ("Rămas", $"{day.Remaining:0} kcal", null),
                ("Apă", $"{day.WaterMl} ml", $"țintă {t.WaterMl}"))
            .When(over, b => b.Alert($"Ai depășit ținta calorică cu {day.Totals.Calories - t.CalorieTarget - day.Burned:0} kcal.", warning: true))
            .When(!over && day.Totals.Calories > 0, b => b.Alert("Te-ai încadrat în ținta calorică. Bravo!"))
            .Heading("Macronutrienți")
            .Progress("Proteine", day.Totals.Protein, t.ProteinG, "g")
            .Progress("Carbohidrați", day.Totals.Carbs, t.CarbsG, "g")
            .Progress("Grăsimi", day.Totals.Fat, t.FatG, "g")
            .Progress("Fibre", day.Totals.Fiber, t.FiberG, "g");

        var mealRows = day.MealGroups.SelectMany(g => g.Entries.Select(e => (IReadOnlyList<string>)
            [g.MealType.ToDisplay(), e.FoodName, $"{e.Grams:0} g", $"{e.Calories:0} kcal"])).ToList();
        builder.Heading("Istoric alimente")
            .When(mealRows.Count > 0, b => b.Table(["Masă", "Aliment", "Cantitate", "Calorii"], mealRows))
            .When(mealRows.Count == 0, b => b.Paragraph("Nu ai înregistrat alimente astăzi."));

        if (day.Exercises.Count > 0)
            builder.Heading("Activitate fizică").Table(["Activitate", "Durată", "Calorii arse"],
                day.Exercises.Select(e => (IReadOnlyList<string>)[e.ExerciseName, $"{e.Minutes} min", $"{e.CaloriesBurned:0} kcal"]));

        if (day.Wellness is { } w)
            builder.Heading("Stare generală").Metrics(
                ("Somn", w.SleepHours is null ? "—" : $"{w.SleepHours:0.#} h", null),
                ("Dispoziție", DisplayExtensions.MoodLabel(w.Mood), null),
                ("Pași", w.Steps?.ToString("N0") ?? "—", $"obiectiv {profile.StepGoal:N0}"));

        return new ReportModel
        {
            Profile = profile, Period = "day", From = today, To = today, Subject = subject,
            Html = builder.BuildHtml(), PlainText = builder.BuildText()
        };
    }

    private async Task<ReportModel> BuildRangeAsync(ProfileDto profile, string period, DateOnly today)
    {
        var days = period == "week" ? 7 : 30;
        var stats = await statistics.GetStatisticsAsync(profile, days);
        var t = calculator.Calculate(profile, today);
        var from = today.AddDays(-days + 1);
        var label = period == "week" ? "săptămânal" : "lunar";
        var weights = stats.Series.Where(s => s.WeightKg.HasValue).ToList();

        var builder = new ReportBuilder()
            .WithAccent(profile.AvatarColor)
            .Title($"Raport {label} Wellness Hub", $"{profile.Name} · {from.ToShortRo()} – {today.ToShortRo()}")
            .Metrics(
                ("Medie calorii", $"{stats.AvgCalories:0}", $"țintă {t.CalorieTarget}"),
                ("Zile înregistrate", $"{stats.LoggedDays.Count()}/{days}", null),
                ("Aderență", $"{stats.AdherencePercent}%", "zile în ±10%"),
                ("Serie", $"{stats.Streak} zile", null))
            .Metrics(
                ("Medie proteine", $"{stats.AvgProtein:0} g", $"țintă {t.ProteinG} g"),
                ("Medie apă", $"{stats.AvgWater:0} ml", $"țintă {t.WaterMl}"),
                ("Medie somn", stats.AvgSleep is { } s ? $"{s:0.0} h" : "—", null),
                ("Ars / zi", $"{stats.AvgBurned:0} kcal", null))
            .When(weights.Count >= 2, b => b.Alert(
                $"Greutate: {weights[0].WeightKg:0.0} kg → {weights[^1].WeightKg:0.0} kg ({weights[^1].WeightKg - weights[0].WeightKg:+0.0;-0.0;0} kg)."))
            .Heading("Evoluție zilnică")
            .Table(["Data", "Consumat", "Ars", "Proteine", "Apă"],
                stats.Series.Select(d => (IReadOnlyList<string>)
                    [d.Date.ToShortRo(), $"{d.Calories:0} kcal", $"{d.Burned:0} kcal", $"{d.Protein:0} g", $"{d.WaterMl} ml"]))
            .When(stats.TopFoods.Count > 0, b => b.Heading("Cele mai consumate alimente")
                .Table(["Aliment", "De câte ori", "Calorii totale"],
                    stats.TopFoods.Take(5).Select(f => (IReadOnlyList<string>)[f.Name, f.Count.ToString(), $"{f.Calories:0} kcal"])));

        return new ReportModel
        {
            Profile = profile, Period = period, From = from, To = today,
            Subject = $"Raport {label} - {profile.Name}", Html = builder.BuildHtml(), PlainText = builder.BuildText()
        };
    }

    public async Task<EmailResult> SendAsync(ProfileDto profile, string period, DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(profile.Email))
            return new EmailResult(false, false, "Profilul nu are o adresă de email. Adăugați una din pagina de profil.");
        var report = await BuildAsync(profile, period, today);
        return await email.SendAsync(profile.Email, report.Subject, report.Html, report.PlainText);
    }
}
