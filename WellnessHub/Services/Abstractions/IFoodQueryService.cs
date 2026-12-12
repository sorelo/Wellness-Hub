using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IFoodQueryService
{
    Task<FoodIndexModel> GetIndexAsync(Guid accountId, string? query, string? category, bool onlyCustom, string sort, int page, int pageSize = 24);
    Task<IReadOnlyList<FoodDto>> QuickSearchAsync(Guid accountId, string query, int take = 12);
    Task<IReadOnlyList<FoodDto>> FrequentFoodsAsync(Guid profileId, int take = 8);
    Task<FoodDto?> GetAsync(Guid accountId, Guid id);
}
