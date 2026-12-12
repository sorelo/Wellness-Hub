using System.Net;
using System.Net.Mail;
using System.Text;
using WellnessHub.Services.Abstractions;

namespace WellnessHub.Services.Implementations;

public class EmailOptions
{
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string? User { get; set; }
    public string? Password { get; set; }
    public string From { get; set; } = "wellnesshub@localhost";
    public string FromName { get; set; } = "Wellness Hub";
    public string PickupDirectory { get; set; } = "App_Data/Emails";
}

/// <summary>
/// Clasă de bază pentru livrarea emailurilor (Template Method + Liskov Substitution).
/// Subclasele configurează canalul de livrare (SMTP real sau fișier .eml local).
/// </summary>
public abstract class BaseEmailService(EmailOptions options, ILogger logger) : IEmailService
{
    protected EmailOptions Options => options;

    public async Task<EmailResult> SendAsync(string to, string subject, string html, string plainText)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(Options.From, Options.FromName),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = html,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };
        message.To.Add(to);
        message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(plainText, Encoding.UTF8, "text/plain"));

        try
        {
            using var client = new SmtpClient();
            ConfigureClient(client, message);
            await client.SendMailAsync(message);
            logger.LogInformation("Email '{Subject}' trimis către {To} ({Service})", subject, to, GetType().Name);
            return CreateSuccessResult(to);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Eroare la trimiterea emailului către {To}", to);
            return new EmailResult(false, false, $"Eroare la trimiterea emailului: {ex.Message}");
        }
    }

    protected abstract void ConfigureClient(SmtpClient client, MailMessage message);
    protected abstract EmailResult CreateSuccessResult(string to);
}

public class SmtpEmailService(EmailOptions options, ILogger<SmtpEmailService> logger)
    : BaseEmailService(options, logger)
{
    protected override void ConfigureClient(SmtpClient client, MailMessage message)
    {
        client.Host = Options.Host!;
        client.Port = Options.Port;
        client.EnableSsl = Options.EnableSsl;
        if (!string.IsNullOrWhiteSpace(Options.User))
        {
            client.Credentials = new NetworkCredential(Options.User, Options.Password);
            message.From = new MailAddress(Options.User, Options.FromName);
        }
    }

    protected override EmailResult CreateSuccessResult(string to) =>
        new(true, false, $"Email trimis cu succes către {to}.");
}

public class LocalFileEmailService(EmailOptions options, IWebHostEnvironment environment, ILogger<LocalFileEmailService> logger)
    : BaseEmailService(options, logger)
{
    protected override void ConfigureClient(SmtpClient client, MailMessage message)
    {
        var dir = Path.IsPathRooted(Options.PickupDirectory)
            ? Options.PickupDirectory
            : Path.Combine(environment.ContentRootPath, Options.PickupDirectory);
        Directory.CreateDirectory(dir);
        client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
        client.PickupDirectoryLocation = dir;
    }

    protected override EmailResult CreateSuccessResult(string to) =>
        new(true, true, $"Mod local: emailul pentru {to} a fost salvat în folderul App_Data/Emails (fișier .eml).");
}
