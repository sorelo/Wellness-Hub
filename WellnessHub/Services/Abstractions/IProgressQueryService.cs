using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IProgressQueryService
{
    Task<ProgressModel> GetProgressAsync(ProfileDto profile, DateOnly date);
}
