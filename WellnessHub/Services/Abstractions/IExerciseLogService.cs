using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IExerciseLogService
{
    Task<ExerciseEntryDto?> AddExerciseAsync(ProfileDto profile, AddExerciseModel model);
    Task<bool> DeleteExerciseAsync(Guid profileId, Guid entryId);
}
