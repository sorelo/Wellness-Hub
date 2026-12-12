using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IExerciseCommandService
{
    Task<ExerciseDto> CreateCustomAsync(Guid accountId, ExerciseFormModel model);
    Task<(bool Success, string Message)> UpdateCustomAsync(Guid accountId, Guid id, ExerciseFormModel model);
    Task<(bool Success, string Message)> DeleteCustomAsync(Guid accountId, Guid id);
}
