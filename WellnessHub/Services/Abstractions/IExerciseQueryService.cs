using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IExerciseQueryService
{
    Task<IReadOnlyList<ExerciseDto>> GetAllAsync(Guid accountId);
    Task<ExerciseDto?> GetAsync(Guid accountId, Guid id);
}
