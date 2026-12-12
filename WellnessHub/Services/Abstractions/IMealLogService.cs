using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IMealLogService
{
    Task<MealEntryDto?> AddMealAsync(ProfileDto profile, AddMealModel model);
    Task<MealEntryDto> AddManualMealAsync(ProfileDto profile, AddManualMealModel model);
    Task<bool> UpdateMealGramsAsync(Guid profileId, Guid entryId, double grams);
    Task<bool> DeleteMealAsync(Guid profileId, Guid entryId);
    Task<int> CopyMealsAsync(ProfileDto profile, CopyMealsModel model);
}
