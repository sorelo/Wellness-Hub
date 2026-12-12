using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IDiaryQueryService
{
    Task<DiaryDayModel> GetDayAsync(ProfileDto profile, DateOnly date);
}
