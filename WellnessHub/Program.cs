using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Infrastructure;
using WellnessHub.Repositories.Abstractions;
using WellnessHub.Repositories.Implementations;
using WellnessHub.Services.Abstractions;
using WellnessHub.Services.Calculations;
using WellnessHub.Services.Events;
using WellnessHub.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Autentificare locala pe baza de cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async ctx =>
            {
                var accountId = ctx.Principal?.GetAccountId();
                if (accountId is not { } id)
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }
                var accounts = ctx.HttpContext.RequestServices.GetRequiredService<IAccountService>();
                if (await accounts.GetAsync(id) is null)
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

// Factory Pattern pentru configurarea bazei de date (Sqlite local sau Postgres in Docker)
IDatabaseProviderFactory dbFactory = new DatabaseProviderFactory(builder.Configuration, builder.Environment);
builder.Services.AddSingleton(dbFactory);
builder.Services.AddDbContext<WellnessDbContext>(dbFactory.MakeConfigurator());

builder.Services.AddSingleton<IPasswordHasher<Account>, PasswordHasher<Account>>();

// Repositories (DIP - serviciile depind doar de interfețe)
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IFoodRepository, FoodRepository>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IMealEntryRepository, MealEntryRepository>();
builder.Services.AddScoped<IExerciseEntryRepository, ExerciseEntryRepository>();
builder.Services.AddScoped<IWaterEntryRepository, WaterEntryRepository>();
builder.Services.AddScoped<IWeightEntryRepository, WeightEntryRepository>();
builder.Services.AddScoped<IWellnessEntryRepository, WellnessEntryRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

// Strategy + Factory Pattern pentru calculul BMR
builder.Services.AddSingleton<IBmrStrategy, MifflinStJeorStrategy>();
builder.Services.AddSingleton<IBmrStrategy, HarrisBenedictStrategy>();
builder.Services.AddSingleton<IBmrStrategy, KatchMcArdleStrategy>();
builder.Services.AddSingleton<IBmrStrategyFactory, BmrStrategyFactory>();
builder.Services.AddSingleton<INutritionCalculator, NutritionCalculator>();

// Observer Pattern pentru alerte și realizări automate
builder.Services.AddScoped<IWellnessEventObserver, CalorieGoalObserver>();
builder.Services.AddScoped<IWellnessEventObserver, WaterGoalObserver>();
builder.Services.AddScoped<IWellnessEventObserver, ActivityObserver>();
builder.Services.AddScoped<IWellnessEventObserver, WeightGoalObserver>();
builder.Services.AddScoped<IWellnessEventObserver, StreakObserver>();
builder.Services.AddScoped<IWellnessEventPublisher, WellnessEventPublisher>();

// Servicii cu interfețe segregate (ISP)
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IAuthSessionService, CookieAuthSessionService>();

builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<IProfileQueryService>(sp => sp.GetRequiredService<ProfileService>());
builder.Services.AddScoped<IProfileCommandService>(sp => sp.GetRequiredService<ProfileService>());

builder.Services.AddScoped<FoodService>();
builder.Services.AddScoped<IFoodQueryService>(sp => sp.GetRequiredService<FoodService>());
builder.Services.AddScoped<IFoodCommandService>(sp => sp.GetRequiredService<FoodService>());

builder.Services.AddScoped<ExerciseService>();
builder.Services.AddScoped<IExerciseQueryService>(sp => sp.GetRequiredService<ExerciseService>());
builder.Services.AddScoped<IExerciseCommandService>(sp => sp.GetRequiredService<ExerciseService>());

builder.Services.AddScoped<DiaryService>();
builder.Services.AddScoped<IDiaryQueryService>(sp => sp.GetRequiredService<DiaryService>());
builder.Services.AddScoped<IMealLogService>(sp => sp.GetRequiredService<DiaryService>());
builder.Services.AddScoped<IExerciseLogService>(sp => sp.GetRequiredService<DiaryService>());
builder.Services.AddScoped<IWaterLogService>(sp => sp.GetRequiredService<DiaryService>());

builder.Services.AddScoped<TrackingService>();
builder.Services.AddScoped<IProgressQueryService>(sp => sp.GetRequiredService<TrackingService>());
builder.Services.AddScoped<IWeightTrackingService>(sp => sp.GetRequiredService<TrackingService>());
builder.Services.AddScoped<IWellnessTrackingService>(sp => sp.GetRequiredService<TrackingService>());

builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<INotificationReader>(sp => sp.GetRequiredService<NotificationService>());
builder.Services.AddScoped<INotificationWriter>(sp => sp.GetRequiredService<NotificationService>());

builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Liskov Substitution pentru livrarea emailurilor (SMTP real sau fișier .eml local)
var emailOptions = builder.Configuration.GetSection("Email").Get<EmailOptions>() ?? new EmailOptions();
builder.Services.AddSingleton(emailOptions);
builder.Services.AddScoped<IEmailService>(sp =>
{
    var opts = sp.GetRequiredService<EmailOptions>();
    if (!string.IsNullOrWhiteSpace(opts.Host))
        return new SmtpEmailService(opts, sp.GetRequiredService<ILogger<SmtpEmailService>>());
    return new LocalFileEmailService(opts, sp.GetRequiredService<IWebHostEnvironment>(), sp.GetRequiredService<ILogger<LocalFileEmailService>>());
});

var app = builder.Build();

await DatabaseSeeder.SeedAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

var roCulture = (CultureInfo)CultureInfo.GetCultureInfo("ro-RO").Clone();
roCulture.NumberFormat = CultureInfo.InvariantCulture.NumberFormat;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(roCulture),
    SupportedCultures = [roCulture],
    SupportedUICultures = [roCulture]
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
