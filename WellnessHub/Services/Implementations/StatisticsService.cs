using System.Globalization;
using System.Text;
using WellnessHub.Database.Enums;
using WellnessHub.Infrastructure;
using WellnessHub.Models;
using WellnessHub.Models.Dtos;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;
using WellnessHub.Services.Events;

namespace WellnessHub.Services.Implementations;

/// <summary>Statistici, tablou de bord și export de date.</summary>
public class StatisticsService(
    IMealEntryRepository mealRepo,
    IExerciseEntryRepository exerciseRepo,
    IWaterEntryRepository waterRepo,
    IWeightEntryRepository weightRepo,
    IWellnessEntryRepository wellnessRepo,
    INutritionCalculator calculator,
    IDiaryQueryService diary,
    INotificationReader notifications) : IStatisticsService
{
    private static readonly string[] Tips =
    [
        "Bea un pahar cu apă înainte de fiecare masă - ajută la sațietate și hidratare.",
        "Proteinele la micul dejun reduc pofta de dulce pe parcursul zilei.",
        "Încearcă regula farfuriei: ½ legume, ¼ proteine, ¼ carbohidrați complecși.",
        "7-9 ore de somn reglează hormonii foamei (grelina și leptina).",
        "O plimbare de 10 minute după masă ajută la controlul glicemiei.",
        "Cântărește-te dimineața, după toaletă, pentru valori comparabile.",
        "Fibrele (legume, leguminoase, cereale integrale) susțin digestia și sațietatea.",
        "Planifică mesele din timp - deciziile luate pe fugă sunt de obicei mai calorice.",
        "Antrenamentele de forță de 2-3 ori pe săptămână mențin masa musculară.",
        "Mănâncă încet: semnalul de sațietate ajunge la creier după ~20 de minute.",
        "Băuturile îndulcite pot ascunde sute de calorii - verifică etichetele.",
        "Respirația profundă 5 minute pe zi reduce nivelul de stres."
    ];

    public async Task<IReadOnlyList<DailyStat>> GetSeriesAsync(Guid profileId, DateOnly from, DateOnly to)
    {
        var meals = await mealRepo.GetByDateRangeAsync(profileId, from, to);
        var exercises = await exerciseRepo.GetByDateRangeAsync(profileId, from, to);
        var water = await waterRepo.GetByDateRangeAsync(profileId, from, to);
        var wellness = (await wellnessRepo.GetByDateRangeAsync(profileId, from, to)).ToDictionary(w => w.Date);
        var weights = (await weightRepo.GetByDateRangeAsync(profileId, from, to)).ToDictionary(w => w.Date, w => w.WeightKg);

        var result = new List<DailyStat>();
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            var day = d;
            var dm = meals.Where(m => m.Date == day).ToList();
            wellness.TryGetValue(day, out var w);
            result.Add(new DailyStat(day,
                Math.Round(dm.Sum(m => m.Calories)),
                Math.Round(exercises.Where(e => e.Date == day).Sum(e => e.CaloriesBurned)),
                Math.Round(dm.Sum(m => m.Protein), 1),
                Math.Round(dm.Sum(m => m.Carbs), 1),
                Math.Round(dm.Sum(m => m.Fat), 1),
                water.Where(x => x.Date == day).Sum(x => x.AmountMl),
                w?.SleepHours, w?.Mood, w?.Steps,
                weights.TryGetValue(day, out var kg) ? kg : null, dm.Count));
        }
        return result;
    }

    public async Task<int> GetStreakAsync(Guid profileId, DateOnly today)
    {
        var dates = await mealRepo.GetDistinctDatesUpToAsync(profileId, today);
        return StreakCalculator.Compute(dates, today);
    }

    public async Task<StatisticsModel> GetStatisticsAsync(ProfileDto profile, int days)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var from = today.AddDays(-days + 1);
        var series = await GetSeriesAsync(profile.Id, from, today);
        var meals = await mealRepo.GetByDateRangeAsync(profile.Id, from, today, includeFood: true);

        var topFoods = meals.GroupBy(m => m.Food.Name)
            .Select(g => new TopFood(g.Key, g.Count(), Math.Round(g.Sum(m => m.Calories))))
            .OrderByDescending(t => t.Count).ThenByDescending(t => t.Calories).Take(10).ToList();

        var byMeal = Enum.GetValues<MealType>()
            .ToDictionary(t => t.ToDisplay(), t => Math.Round(meals.Where(m => m.MealType == t).Sum(m => m.Calories)));

        return new StatisticsModel
        {
            Profile = profile,
            Targets = calculator.Calculate(profile, today),
            Days = days,
            Series = series,
            TopFoods = topFoods,
            CaloriesByMeal = byMeal,
            Streak = await GetStreakAsync(profile.Id, today)
        };
    }

    public async Task<DashboardModel> GetDashboardAsync(ProfileDto profile, DateOnly today)
    {
        var day = await diary.GetDayAsync(profile, today);
        var week = await GetSeriesAsync(profile.Id, today.AddDays(-6), today);
        var weights = await weightRepo.GetAllOrderedAsync(profile.Id);

        double? change30 = null;
        if (weights.Count > 1)
        {
            var reference = weights.LastOrDefault(w => w.Date <= today.AddDays(-30)) ?? weights[0];
            change30 = Math.Round(weights[^1].WeightKg - reference.WeightKg, 1);
        }

        return new DashboardModel
        {
            Today = day,
            Week = week,
            Streak = await GetStreakAsync(profile.Id, today),
            LatestWeight = weights.Count > 0 ? weights[^1].WeightKg : profile.WeightKg,
            WeightChange30Days = change30,
            RecentNotifications = await notifications.GetAsync(profile.Id, 5),
            Tip = Tips[today.DayOfYear % Tips.Length],
            WellnessScore = ComputeWellnessScore(day)
        };
    }

    private static int ComputeWellnessScore(DiaryDayModel day)
    {
        double score = 0;
        if (day.Totals.Calories > 0)
        {
            var target = day.Targets.CalorieTarget + day.Burned;
            var deviation = Math.Abs(day.Totals.Calories - target) / target;
            score += 30 * Math.Clamp(1 - deviation, 0, 1);
        }
        score += 20 * Math.Clamp(day.WaterMl / (double)day.Targets.WaterMl, 0, 1);
        if (day.Wellness?.SleepHours is { } sleep)
            score += sleep is >= 7 and <= 9 ? 20 : Math.Max(0, 20 - Math.Abs(sleep - 8) * 5);
        var stepsRatio = day.Wellness?.Steps is { } steps ? steps / (double)day.Profile.StepGoal : 0;
        score += 15 * Math.Clamp(Math.Max(day.Burned / 300.0, stepsRatio), 0, 1);
        if (day.Wellness?.Mood is { } mood) score += 15 * (mood - 1) / 4.0;
        return (int)Math.Round(score);
    }

    public async Task<byte[]> ExportCsvAsync(ProfileDto profile, DateOnly from, DateOnly to)
    {
        var series = await GetSeriesAsync(profile.Id, from, to);
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("Data;Calorii consumate;Calorii arse;Proteine (g);Carbohidrati (g);Grasimi (g);Apa (ml);Somn (ore);Dispozitie;Pasi;Greutate (kg);Nr. alimente");
        foreach (var s in series)
        {
            sb.AppendLine(string.Join(';',
                s.Date.ToString("dd.MM.yyyy"), s.Calories.ToString(inv), s.Burned.ToString(inv),
                s.Protein.ToString(inv), s.Carbs.ToString(inv), s.Fat.ToString(inv), s.WaterMl,
                s.SleepHours?.ToString(inv) ?? "", s.Mood?.ToString() ?? "", s.Steps?.ToString() ?? "",
                s.WeightKg?.ToString(inv) ?? "", s.MealCount));
        }
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(sb.ToString())];
    }
}
