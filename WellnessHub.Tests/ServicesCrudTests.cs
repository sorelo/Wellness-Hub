using WellnessHub.Database.Entities;
using WellnessHub.Database.Enums;
using WellnessHub.Models;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Services.Calculations;
using WellnessHub.Services.Implementations;
using Xunit;

namespace WellnessHub.Tests;

public class ServicesCrudTests
{
    private sealed class InMemoryProfileRepo : IProfileRepository
    {
        public List<Profile> Items { get; } = [];
        public Task<IReadOnlyList<Profile>> GetByAccountAsync(Guid accountId) =>
            Task.FromResult<IReadOnlyList<Profile>>(Items.Where(p => p.AccountId == accountId).ToList());
        public Task<Profile?> GetByIdAsync(Guid accountId, Guid profileId) =>
            Task.FromResult(Items.FirstOrDefault(p => p.AccountId == accountId && p.Id == profileId));
        public Task AddAsync(Profile profile) { Items.Add(profile); return Task.CompletedTask; }
        public Task UpdateAsync(Profile profile) => Task.CompletedTask;
        public Task DeleteAsync(Profile profile) { Items.Remove(profile); return Task.CompletedTask; }
        public Task UpdateWeightAsync(Guid profileId, double weightKg) => Task.CompletedTask;
    }

    private sealed class InMemoryAccountRepo : IAccountRepository
    {
        public Task<Account?> GetByIdAsync(Guid id) => Task.FromResult<Account?>(null);
        public Task<Account?> GetByEmailAsync(string normalizedEmail) => Task.FromResult<Account?>(null);
        public Task<bool> EmailExistsAsync(string normalizedEmail) => Task.FromResult(false);
        public Task AddAsync(Account account) => Task.CompletedTask;
        public Task UpdateAsync(Account account) => Task.CompletedTask;
        public Task DeleteAsync(Account account) => Task.CompletedTask;
    }

    private sealed class InMemoryWeightRepo : IWeightEntryRepository
    {
        public Task<IReadOnlyList<WeightEntry>> GetFromDateAsync(Guid profileId, DateOnly from) => Task.FromResult<IReadOnlyList<WeightEntry>>([]);
        public Task<IReadOnlyList<WeightEntry>> GetAllOrderedAsync(Guid profileId) => Task.FromResult<IReadOnlyList<WeightEntry>>([]);
        public Task<WeightEntry?> GetByDateAsync(Guid profileId, DateOnly date) => Task.FromResult<WeightEntry?>(null);
        public Task<IReadOnlyList<WeightEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to) => Task.FromResult<IReadOnlyList<WeightEntry>>([]);
        public Task<WeightEntry?> GetByIdAsync(Guid profileId, Guid id) => Task.FromResult<WeightEntry?>(null);
        public Task<DateOnly?> GetLatestDateExcludingAsync(Guid profileId, Guid excludeId) => Task.FromResult<DateOnly?>(null);
        public Task AddAsync(WeightEntry entry) => Task.CompletedTask;
        public Task UpdateAsync(WeightEntry entry) => Task.CompletedTask;
        public Task DeleteAsync(WeightEntry entry) => Task.CompletedTask;
    }

    private sealed class InMemoryMealRepo : IMealEntryRepository
    {
        public Task<IReadOnlyList<MealEntry>> GetByDateAsync(Guid profileId, DateOnly date) => Task.FromResult<IReadOnlyList<MealEntry>>([]);
        public Task<IReadOnlyList<MealEntry>> GetByDateAndMealAsync(Guid profileId, DateOnly date, MealType? mealType) => Task.FromResult<IReadOnlyList<MealEntry>>([]);
        public Task<IReadOnlyList<MealEntry>> GetByDateRangeAsync(Guid profileId, DateOnly from, DateOnly to, bool includeFood = false) => Task.FromResult<IReadOnlyList<MealEntry>>([]);
        public Task<MealEntry?> GetByIdAsync(Guid profileId, Guid id, bool includeFood = false) => Task.FromResult<MealEntry?>(null);
        public Task<IReadOnlyList<DateOnly>> GetDistinctDatesUpToAsync(Guid profileId, DateOnly maxDate) => Task.FromResult<IReadOnlyList<DateOnly>>([]);
        public Task<int> CountDistinctDaysAsync(Guid profileId) => Task.FromResult(0);
        public Task<IReadOnlyList<Guid>> GetFrequentFoodIdsAsync(Guid profileId, int take) => Task.FromResult<IReadOnlyList<Guid>>([]);
        public Task AddAsync(MealEntry entry) => Task.CompletedTask;
        public Task AddRangeAsync(IEnumerable<MealEntry> entries) => Task.CompletedTask;
        public Task UpdateAsync(MealEntry entry) => Task.CompletedTask;
        public Task DeleteAsync(MealEntry entry) => Task.CompletedTask;
    }

    private sealed class InMemoryFoodRepo : IFoodRepository
    {
        public List<Food> Items { get; } = [];
        public HashSet<Guid> UsedFoodIds { get; } = [];
        public Task<IReadOnlyList<Food>> GetVisibleAsync(Guid accountId, string? category, bool onlyCustom) =>
            Task.FromResult<IReadOnlyList<Food>>(Items.Where(f => f.CreatedByAccountId == null || f.CreatedByAccountId == accountId).ToList());
        public Task<Food?> GetByIdVisibleAsync(Guid accountId, Guid id) =>
            Task.FromResult(Items.FirstOrDefault(f => f.Id == id));
        public Task<Food?> GetOwnedByIdAsync(Guid accountId, Guid id) =>
            Task.FromResult(Items.FirstOrDefault(f => f.Id == id && f.CreatedByAccountId == accountId));
        public Task<IReadOnlyList<string>> GetCategoriesAsync() =>
            Task.FromResult<IReadOnlyList<string>>(Items.Select(f => f.Category).Distinct().ToList());
        public Task<IReadOnlyList<Food>> GetByIdsAsync(IEnumerable<Guid> ids) =>
            Task.FromResult<IReadOnlyList<Food>>(Items.Where(f => ids.Contains(f.Id)).ToList());
        public Task<IReadOnlyList<string>> GetNamesByOwnerAsync(Guid? accountId) =>
            Task.FromResult<IReadOnlyList<string>>(Items.Where(f => f.CreatedByAccountId == accountId).Select(f => f.Name).ToList());
        public Task AddAsync(Food food) { Items.Add(food); return Task.CompletedTask; }
        public Task AddRangeAsync(IEnumerable<Food> foods) { Items.AddRange(foods); return Task.CompletedTask; }
        public Task UpdateAsync(Food food) => Task.CompletedTask;
        public Task DeleteAsync(Food food) { Items.Remove(food); return Task.CompletedTask; }
        public Task<bool> IsUsedInMealsAsync(Guid foodId) => Task.FromResult(UsedFoodIds.Contains(foodId));
    }

    [Fact]
    public async Task ProfileService_DeleteWithFallback_BlocksLastProfileAndSwitchesWhenActiveDeleted()
    {
        var accountId = Guid.NewGuid();
        var repo = new InMemoryProfileRepo();
        var p1 = new Profile { Id = Guid.NewGuid(), AccountId = accountId, Name = "P1", BirthDate = new DateOnly(2000, 1, 1) };
        var p2 = new Profile { Id = Guid.NewGuid(), AccountId = accountId, Name = "P2", BirthDate = new DateOnly(2001, 1, 1) };
        repo.Items.AddRange([p1, p2]);

        var calc = new NutritionCalculator(new BmrStrategyFactory([new MifflinStJeorStrategy()]));
        var service = new ProfileService(repo, new InMemoryAccountRepo(), new InMemoryWeightRepo(), new InMemoryMealRepo(), calc);

        var res1 = await service.DeleteWithFallbackAsync(accountId, p1.Id, p1.Id);
        Assert.True(res1.Success);
        Assert.Equal(p2.Id, res1.NewActiveProfileId);

        var res2 = await service.DeleteWithFallbackAsync(accountId, p2.Id, p2.Id);
        Assert.False(res2.Success);
    }

    [Fact]
    public async Task FoodService_SupportsCreateUpdateDelete_AndBlocksUsedFoodDeletion()
    {
        var accountId = Guid.NewGuid();
        var foodRepo = new InMemoryFoodRepo();
        var service = new FoodService(foodRepo, new InMemoryMealRepo());

        var created = await service.CreateCustomAsync(accountId, new FoodFormModel
        {
            Name = "Baton ovăz", Category = "Gustări", Calories = 350, Protein = 12, Carbs = 55, Fat = 9, Fiber = 6
        });
        Assert.True(created.IsCustom);

        var updated = await service.UpdateCustomAsync(accountId, created.Id, new FoodFormModel
        {
            Name = "Baton ovăz proteic", Category = "Gustări", Calories = 380, Protein = 20, Carbs = 45, Fat = 10, Fiber = 7
        });
        Assert.True(updated.Success);
        Assert.Equal(380, foodRepo.Items.Single().Calories);

        foodRepo.UsedFoodIds.Add(created.Id);
        var blocked = await service.DeleteCustomAsync(accountId, created.Id);
        Assert.False(blocked.Success);

        foodRepo.UsedFoodIds.Remove(created.Id);
        var deleted = await service.DeleteCustomAsync(accountId, created.Id);
        Assert.True(deleted.Success);
        Assert.Empty(foodRepo.Items);
    }
}
