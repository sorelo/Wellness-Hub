using System.Globalization;
using System.Text;
using WellnessHub.Database.Entities;
using WellnessHub.Infrastructure;
using WellnessHub.Models;
using WellnessHub.Models.Dtos;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Mappings;

namespace WellnessHub.Services.Implementations;

/// <summary>Gestionarea catalogului de alimente (căutare, paginare, CRUD personal, import CSV).</summary>
public class FoodService(IFoodRepository foodRepo, IMealEntryRepository mealRepo)
    : IFoodQueryService, IFoodCommandService
{
    public async Task<FoodIndexModel> GetIndexAsync(Guid accountId, string? query, string? category,
        bool onlyCustom, string sort, int page, int pageSize = 24)
    {
        IEnumerable<Food> foods = await foodRepo.GetVisibleAsync(accountId, category, onlyCustom);
        var q = TextNormalizer.Normalize(query);
        if (q.Length > 0) foods = foods.Where(f => TextNormalizer.Normalize(f.Name).Contains(q));

        foods = sort switch
        {
            "calories" => foods.OrderBy(f => f.Calories),
            "calories_desc" => foods.OrderByDescending(f => f.Calories),
            "protein" => foods.OrderByDescending(f => f.Protein),
            "category" => foods.OrderBy(f => f.Category).ThenBy(f => f.Name),
            _ => foods.OrderBy(f => f.Name, StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), true))
        };

        var list = foods.Select(f => f.ToDto()).ToList();
        page = Math.Max(1, page);
        var paged = new PagedResult<FoodDto>(list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), page, pageSize, list.Count);
        var categories = await foodRepo.GetCategoriesAsync();

        return new FoodIndexModel
        {
            Foods = paged,
            Categories = categories,
            Query = query,
            Category = category,
            OnlyCustom = onlyCustom,
            Sort = sort
        };
    }

    public async Task<IReadOnlyList<FoodDto>> QuickSearchAsync(Guid accountId, string query, int take = 12)
    {
        var q = TextNormalizer.Normalize(query);
        if (q.Length == 0) return [];
        var all = await foodRepo.GetVisibleAsync(accountId, null, false);
        return all
            .Select(f => (Food: f, Name: TextNormalizer.Normalize(f.Name)))
            .Where(x => x.Name.Contains(q))
            .OrderBy(x => x.Name.StartsWith(q) ? 0 : 1).ThenBy(x => x.Name.Length)
            .Take(take).Select(x => x.Food.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<FoodDto>> FrequentFoodsAsync(Guid profileId, int take = 8)
    {
        var ids = await mealRepo.GetFrequentFoodIdsAsync(profileId, take);
        if (ids.Count == 0) return [];
        var foods = await foodRepo.GetByIdsAsync(ids);
        return ids.Select(id => foods.FirstOrDefault(f => f.Id == id))
            .Where(f => f is not null)
            .Select(f => f!.ToDto()).ToList();
    }

    public async Task<FoodDto?> GetAsync(Guid accountId, Guid id) =>
        (await foodRepo.GetByIdVisibleAsync(accountId, id))?.ToDto();

    public async Task<FoodDto> CreateCustomAsync(Guid accountId, FoodFormModel model)
    {
        var food = new Food { Id = Guid.NewGuid(), CreatedByAccountId = accountId };
        model.ApplyTo(food);
        await foodRepo.AddAsync(food);
        return food.ToDto();
    }

    public async Task<(bool Success, string Message)> UpdateCustomAsync(Guid accountId, Guid id, FoodFormModel model)
    {
        var food = await foodRepo.GetOwnedByIdAsync(accountId, id);
        if (food is null) return (false, "Alimentul nu există sau nu vă aparține.");
        model.ApplyTo(food);
        await foodRepo.UpdateAsync(food);
        return (true, $"Alimentul „{food.Name}” a fost actualizat.");
    }

    public async Task<(bool Success, string Message)> DeleteCustomAsync(Guid accountId, Guid id)
    {
        var food = await foodRepo.GetOwnedByIdAsync(accountId, id);
        if (food is null) return (false, "Alimentul nu există sau nu vă aparține.");
        if (await foodRepo.IsUsedInMealsAsync(id))
            return (false, $"„{food.Name}” este folosit în jurnal și nu poate fi șters.");
        await foodRepo.DeleteAsync(food);
        return (true, $"„{food.Name}” a fost șters din catalog.");
    }

    public async Task<int> ImportCsvAsync(Guid? accountId, Stream csv)
    {
        using var reader = new StreamReader(csv, Encoding.UTF8);
        var existing = (await foodRepo.GetNamesByOwnerAsync(accountId))
            .Select(TextNormalizer.Normalize).ToHashSet();
        var toAdd = new List<Food>();

        while (await reader.ReadLineAsync() is { } line)
        {
            line = line.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var sep = line.Contains(';') ? ';' : ',';
            var parts = line.Split(sep).Select(p => p.Trim()).ToArray();

            Food? food = parts.Length switch
            {
                2 when TryNum(parts[1], out var kcal) => new Food { Name = parts[0], Category = "Importate", Calories = kcal },
                >= 7 when TryNum(parts[2], out var kcal) => new Food
                {
                    Name = parts[0],
                    Category = string.IsNullOrWhiteSpace(parts[1]) ? "Altele" : parts[1],
                    Calories = kcal,
                    Protein = Num(parts[3]),
                    Carbs = Num(parts[4]),
                    Fat = Num(parts[5]),
                    Fiber = Num(parts[6]),
                    ServingGrams = parts.Length > 7 && TryNum(parts[7], out var sg) ? sg : null,
                    ServingName = parts.Length > 8 && parts[8].Length > 0 ? parts[8] : null
                },
                _ => null
            };
            if (food is null || string.IsNullOrWhiteSpace(food.Name)) continue;

            var key = TextNormalizer.Normalize(food.Name);
            if (!existing.Add(key)) continue;

            food.Id = Guid.NewGuid();
            food.Name = char.ToUpper(food.Name[0]) + food.Name[1..];
            food.CreatedByAccountId = accountId;
            toAdd.Add(food);
        }

        if (toAdd.Count > 0) await foodRepo.AddRangeAsync(toAdd);
        return toAdd.Count;
    }

    private static bool TryNum(string s, out double value) =>
        double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private static double Num(string s) => TryNum(s, out var v) ? v : 0;
}

/// <summary>Gestionarea catalogului de activități sportive (valori MET).</summary>
public class ExerciseService(IExerciseRepository exerciseRepo)
    : IExerciseQueryService, IExerciseCommandService
{
    public async Task<IReadOnlyList<ExerciseDto>> GetAllAsync(Guid accountId) =>
        (await exerciseRepo.GetVisibleAsync(accountId)).Select(e => e.ToDto()).ToList();

    public async Task<ExerciseDto?> GetAsync(Guid accountId, Guid id) =>
        (await exerciseRepo.GetByIdVisibleAsync(accountId, id))?.ToDto();

    public async Task<ExerciseDto> CreateCustomAsync(Guid accountId, ExerciseFormModel model)
    {
        var exercise = new Exercise { Id = Guid.NewGuid(), CreatedByAccountId = accountId };
        model.ApplyTo(exercise);
        await exerciseRepo.AddAsync(exercise);
        return exercise.ToDto();
    }

    public async Task<(bool Success, string Message)> UpdateCustomAsync(Guid accountId, Guid id, ExerciseFormModel model)
    {
        var exercise = await exerciseRepo.GetOwnedByIdAsync(accountId, id);
        if (exercise is null) return (false, "Activitatea nu există sau nu vă aparține.");
        model.ApplyTo(exercise);
        await exerciseRepo.UpdateAsync(exercise);
        return (true, $"Activitatea „{exercise.Name}” a fost actualizată.");
    }

    public async Task<(bool Success, string Message)> DeleteCustomAsync(Guid accountId, Guid id)
    {
        var exercise = await exerciseRepo.GetOwnedByIdAsync(accountId, id);
        if (exercise is null) return (false, "Activitatea nu există sau nu vă aparține.");
        if (await exerciseRepo.IsUsedInEntriesAsync(id))
            return (false, $"„{exercise.Name}” este folosită în jurnal și nu poate fi ștearsă.");
        await exerciseRepo.DeleteAsync(exercise);
        return (true, $"„{exercise.Name}” a fost ștearsă.");
    }
}
