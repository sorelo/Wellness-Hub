using WellnessHub.Database.Enums;
using WellnessHub.Models.Dtos;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;

namespace WellnessHub.Services.Events;

public enum WellnessEventKind
{
    MealLogged,
    ExerciseLogged,
    WaterLogged,
    WeightLogged,
    WellnessLogged
}

public record WellnessEvent(WellnessEventKind Kind, ProfileDto Profile, DateOnly Date);

public interface IWellnessEventObserver
{
    Task OnEventAsync(WellnessEvent e);
}

public interface IWellnessEventPublisher
{
    Task PublishAsync(WellnessEvent e);
}

public class WellnessEventPublisher(IEnumerable<IWellnessEventObserver> observers, ILogger<WellnessEventPublisher> logger)
    : IWellnessEventPublisher
{
    public async Task PublishAsync(WellnessEvent e)
    {
        foreach (var observer in observers)
        {
            try
            {
                await observer.OnEventAsync(e);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Observatorul {Observer} a eșuat pentru {Event}", observer.GetType().Name, e.Kind);
            }
        }
    }
}

public static class StreakCalculator
{
    public static int Compute(IEnumerable<DateOnly> loggedDates, DateOnly today)
    {
        var set = loggedDates.ToHashSet();
        var day = set.Contains(today) ? today : today.AddDays(-1);
        var streak = 0;
        while (set.Contains(day))
        {
            streak++;
            day = day.AddDays(-1);
        }
        return streak;
    }
}

public class CalorieGoalObserver(
    IMealEntryRepository mealRepo,
    IExerciseEntryRepository exerciseRepo,
    INutritionCalculator calculator,
    INotificationWriter notifications,
    IEmailService email) : IWellnessEventObserver
{
    public async Task OnEventAsync(WellnessEvent e)
    {
        if (e.Kind != WellnessEventKind.MealLogged) return;
        var p = e.Profile;
        var targets = calculator.Calculate(p, e.Date);
        var meals = await mealRepo.GetByDateRangeAsync(p.Id, e.Date, e.Date);
        var burned = await exerciseRepo.SumCaloriesByDateAsync(p.Id, e.Date);
        var calories = meals.Sum(m => m.Calories);
        var protein = meals.Sum(m => m.Protein);
        var limit = targets.CalorieTarget + burned;

        if (calories > limit + 100)
        {
            var created = await notifications.CreateAsync(p.Id, "Țintă calorică depășită",
                $"Ai consumat {calories:0} kcal din {limit:0} kcal disponibile ({calories - limit:0} kcal peste țintă).",
                NotificationType.Warning, $"cal-over-{e.Date:yyyyMMdd}");

            if (created && p.EmailNotifications && !string.IsNullOrWhiteSpace(p.Email))
            {
                var html = $"""
                    <div style="font-family:Segoe UI,Arial,sans-serif;max-width:560px">
                      <h2 style="color:#ef4444">Alertă Wellness Hub</h2>
                      <p>Salut, <b>{p.Name}</b>!</p>
                      <p>Pe data de <b>{e.Date:dd.MM.yyyy}</b> ai consumat <b>{calories:0} kcal</b>,
                      depășind ținta zilnică de <b>{limit:0} kcal</b> cu {calories - limit:0} kcal.</p>
                      <p>Sfat: o plimbare de 30 de minute arde aproximativ {calculator.ExerciseCalories(4.3, p.WeightKg, 30):0} kcal.</p>
                    </div>
                    """;
                await email.SendAsync(p.Email!, "ALERTĂ: Depășire limită calorică - Wellness Hub", html,
                    $"Salut, {p.Name}! Ai consumat {calories:0} kcal, depășind ținta de {limit:0} kcal.");
            }
        }

        if (protein >= targets.ProteinG)
        {
            await notifications.CreateAsync(p.Id, "Obiectiv proteine atins",
                $"Ai atins necesarul de {targets.ProteinG} g proteine pentru azi.",
                NotificationType.Success, $"protein-{e.Date:yyyyMMdd}");
        }
    }
}

public class WaterGoalObserver(
    IWaterEntryRepository waterRepo,
    INutritionCalculator calculator,
    INotificationWriter notifications) : IWellnessEventObserver
{
    public async Task OnEventAsync(WellnessEvent e)
    {
        if (e.Kind != WellnessEventKind.WaterLogged) return;
        var target = calculator.Calculate(e.Profile, e.Date).WaterMl;
        var total = await waterRepo.SumByDateAsync(e.Profile.Id, e.Date);
        if (total >= target)
        {
            await notifications.CreateAsync(e.Profile.Id, "Hidratare completă",
                $"Felicitări! Ai băut {total} ml de apă și ai atins ținta de {target} ml.",
                NotificationType.Achievement, $"water-{e.Date:yyyyMMdd}");
        }
    }
}

public class ActivityObserver(
    IExerciseEntryRepository exerciseRepo,
    IWellnessEntryRepository wellnessRepo,
    INotificationWriter notifications) : IWellnessEventObserver
{
    public async Task OnEventAsync(WellnessEvent e)
    {
        var p = e.Profile;
        if (e.Kind == WellnessEventKind.ExerciseLogged)
        {
            var burned = await exerciseRepo.SumCaloriesByDateAsync(p.Id, e.Date);
            if (burned >= 300)
                await notifications.CreateAsync(p.Id, "Zi activă",
                    $"Ai ars {burned:0} kcal prin sport astăzi. Continuă tot așa!",
                    NotificationType.Achievement, $"active-{e.Date:yyyyMMdd}");
        }
        else if (e.Kind == WellnessEventKind.WellnessLogged)
        {
            var entry = await wellnessRepo.GetByDateAsync(p.Id, e.Date);
            if (entry?.Steps >= p.StepGoal)
                await notifications.CreateAsync(p.Id, "Obiectiv de pași atins",
                    $"{entry.Steps:N0} pași din {p.StepGoal:N0}. Excelent!",
                    NotificationType.Achievement, $"steps-{e.Date:yyyyMMdd}");
            if (entry?.SleepHours is < 6)
                await notifications.CreateAsync(p.Id, "Somn insuficient",
                    $"Ai dormit doar {entry.SleepHours:0.#} ore. Adulții au nevoie de 7-9 ore de somn pentru recuperare.",
                    NotificationType.Warning, $"sleep-{e.Date:yyyyMMdd}");
        }
    }
}

public class WeightGoalObserver(
    IWeightEntryRepository weightRepo,
    INotificationWriter notifications) : IWellnessEventObserver
{
    public async Task OnEventAsync(WellnessEvent e)
    {
        if (e.Kind != WellnessEventKind.WeightLogged) return;
        var p = e.Profile;
        var weights = await weightRepo.GetAllOrderedAsync(p.Id);
        if (weights.Count == 0) return;
        var first = weights[0].WeightKg;
        var current = weights[^1].WeightKg;

        if (p.TargetWeightKg is { } target && p.Goal != GoalType.Maintain)
        {
            var reached = p.Goal == GoalType.Lose ? current <= target : current >= target;
            if (reached)
                await notifications.CreateAsync(p.Id, "Greutate țintă atinsă",
                    $"Ai ajuns la {current:0.0} kg - obiectivul tău de {target:0.0} kg. Felicitări!",
                    NotificationType.Achievement, $"target-weight-{target:0.0}");
        }

        var change = p.Goal == GoalType.Gain ? current - first : first - current;
        var milestone = (int)Math.Floor(change);
        if (milestone >= 1 && p.Goal != GoalType.Maintain)
            await notifications.CreateAsync(p.Id, $"Reper atins: {milestone} kg",
                p.Goal == GoalType.Gain ? $"Ai câștigat {change:0.0} kg de la început." : $"Ai slăbit {change:0.0} kg de la început.",
                NotificationType.Achievement, $"weight-milestone-{milestone}");
    }
}

public class StreakObserver(
    IMealEntryRepository mealRepo,
    INotificationWriter notifications) : IWellnessEventObserver
{
    private static readonly int[] Milestones = [3, 7, 14, 30, 60, 100, 365];

    public async Task OnEventAsync(WellnessEvent e)
    {
        if (e.Kind != WellnessEventKind.MealLogged) return;
        var today = DateOnly.FromDateTime(DateTime.Today);
        var dates = await mealRepo.GetDistinctDatesUpToAsync(e.Profile.Id, today);
        var streak = StreakCalculator.Compute(dates, today);
        if (Milestones.Contains(streak))
        {
            var start = today.AddDays(-streak + 1);
            await notifications.CreateAsync(e.Profile.Id, $"Serie de {streak} zile",
                $"Ai completat jurnalul alimentar {streak} zile la rând. Consecvența aduce rezultate!",
                NotificationType.Achievement, $"streak-{streak}-{start:yyyyMMdd}");
        }
    }
}
