using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IFoodCommandService
{
    Task<FoodDto> CreateCustomAsync(Guid accountId, FoodFormModel model);
    Task<(bool Success, string Message)> UpdateCustomAsync(Guid accountId, Guid id, FoodFormModel model);
    Task<(bool Success, string Message)> DeleteCustomAsync(Guid accountId, Guid id);
    Task<int> ImportCsvAsync(Guid? accountId, Stream csv);
}
