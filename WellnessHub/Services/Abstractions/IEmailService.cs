namespace WellnessHub.Services.Abstractions;

public record EmailResult(bool Success, bool SavedLocally, string Message);

public interface IEmailService
{
    Task<EmailResult> SendAsync(string to, string subject, string html, string plainText);
}
