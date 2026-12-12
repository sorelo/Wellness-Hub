using Microsoft.EntityFrameworkCore;

namespace WellnessHub.Infrastructure;

public interface IDatabaseProviderFactory
{
    string Provider { get; }
    Action<DbContextOptionsBuilder> MakeConfigurator();
}

/// <summary>
/// Factory pentru selectarea furnizorului de bază de date din configurare ("Database:Provider": Sqlite sau Postgres).
/// </summary>
public class DatabaseProviderFactory(IConfiguration configuration, IWebHostEnvironment environment)
    : IDatabaseProviderFactory
{
    public string Provider => configuration["Database:Provider"]?.Trim().ToLowerInvariant() ?? "sqlite";

    public Action<DbContextOptionsBuilder> MakeConfigurator() => Provider switch
    {
        "postgres" or "postgresql" or "npgsql" => options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgres")),
        "sqlite" => options =>
            options.UseSqlite(BuildSqliteConnectionString()),
        _ => throw new InvalidOperationException($"Furnizor de bază de date necunoscut: '{Provider}'. Folosiți 'Sqlite' sau 'Postgres'.")
    };

    private string BuildSqliteConnectionString()
    {
        var configured = configuration.GetConnectionString("Sqlite") ?? "Data Source=App_Data/wellnesshub.db";
        const string prefix = "Data Source=";
        if (!configured.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return configured;
        var path = configured[prefix.Length..].Split(';')[0];
        if (!Path.IsPathRooted(path)) path = Path.Combine(environment.ContentRootPath, path);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        return $"{prefix}{path}";
    }
}
