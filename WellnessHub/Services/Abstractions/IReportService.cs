using WellnessHub.Models;
using WellnessHub.Models.Dtos;

namespace WellnessHub.Services.Abstractions;

public interface IReportService
{
    Task<ReportModel> BuildAsync(ProfileDto profile, string period, DateOnly today);
    Task<EmailResult> SendAsync(ProfileDto profile, string period, DateOnly today);
}
