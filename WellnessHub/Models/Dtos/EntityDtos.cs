using WellnessHub.Database.Enums;

namespace WellnessHub.Models.Dtos;

public record AccountDto(Guid Id, string Email, string DisplayName, DateTime CreatedAt);

public record ProfileDto(
    Guid Id,
    Guid AccountId,
    string Name,
    string? Email,
    DateOnly BirthDate,
    Sex Sex,
    double HeightCm,
    double WeightKg,
    double? BodyFatPercent,
    ActivityLevel ActivityLevel,
    GoalType Goal,
    double WeeklyRateKg,
    double? TargetWeightKg,
    BmrFormula Formula,
    int ProteinPercent,
    int CarbsPercent,
    int FatPercent,
    int? CustomCalorieTarget,
    int? CustomWaterTargetMl,
    int StepGoal,
    bool EmailNotifications,
    string AvatarColor,
    DateTime CreatedAt)
{
    public int AgeAt(DateOnly date)
    {
        var age = date.Year - BirthDate.Year;
        if (BirthDate > date.AddYears(-age)) age--;
        return age;
    }
}

public record FoodDto(
    Guid Id,
    string Name,
    string Category,
    double Calories,
    double Protein,
    double Carbs,
    double Fat,
    double Fiber,
    double? ServingGrams,
    string? ServingName,
    bool IsCustom);

public record ExerciseDto(
    Guid Id,
    string Name,
    string Category,
    double Met,
    bool IsCustom);

public record MealEntryDto(
    Guid Id,
    Guid ProfileId,
    Guid FoodId,
    string FoodName,
    DateOnly Date,
    MealType MealType,
    double Grams,
    double Calories,
    double Protein,
    double Carbs,
    double Fat,
    double Fiber,
    DateTime CreatedAt);

public record ExerciseEntryDto(
    Guid Id,
    Guid ProfileId,
    Guid ExerciseId,
    string ExerciseName,
    DateOnly Date,
    int Minutes,
    double CaloriesBurned,
    DateTime CreatedAt);

public record WaterEntryDto(
    Guid Id,
    Guid ProfileId,
    DateOnly Date,
    int AmountMl,
    DateTime CreatedAt);

public record WeightEntryDto(
    Guid Id,
    Guid ProfileId,
    DateOnly Date,
    double WeightKg,
    double? WaistCm,
    string? Note);

public record WellnessEntryDto(
    Guid Id,
    Guid ProfileId,
    DateOnly Date,
    double? SleepHours,
    int? SleepQuality,
    int? Mood,
    int? Stress,
    int? Energy,
    int? Steps,
    string? Notes);

public record NotificationDto(
    Guid Id,
    Guid ProfileId,
    string Title,
    string Message,
    NotificationType Type,
    bool IsRead,
    DateTime CreatedAt);

public record ProfileDeleteResult(bool Success, string Message, Guid? NewActiveProfileId);
