namespace WellnessHub.Database.Enums;

/// <summary>Sexul biologic - folosit in formulele de calcul ale ratei metabolice bazale.</summary>
public enum Sex
{
    Male = 0,
    Female = 1
}

/// <summary>
/// Nivelul de activitate fizica (echivalentul campului "nivelActivitate" din aplicatia Java).
/// Fiecare nivel are asociat un multiplicator PAL (Physical Activity Level).
/// </summary>
public enum ActivityLevel
{
    Sedentary = 0,      // 1.2   - birou, fara sport
    Light = 1,          // 1.375 - 1-3 zile sport / saptamana
    Moderate = 2,       // 1.55  - 3-5 zile sport / saptamana
    Active = 3,         // 1.725 - 6-7 zile sport / saptamana
    VeryActive = 4      // 1.9   - munca fizica + antrenamente zilnice
}

/// <summary>Obiectivul utilizatorului fata de greutatea corporala.</summary>
public enum GoalType
{
    Lose = 0,
    Maintain = 1,
    Gain = 2
}

/// <summary>Formula folosita pentru calculul BMR (Strategy Pattern).</summary>
public enum BmrFormula
{
    MifflinStJeor = 0,
    HarrisBenedict = 1,
    KatchMcArdle = 2
}

/// <summary>Tipul mesei din jurnalul alimentar.</summary>
public enum MealType
{
    Breakfast = 0,
    Lunch = 1,
    Dinner = 2,
    Snack = 3
}

/// <summary>Tipul unei notificari in aplicatie.</summary>
public enum NotificationType
{
    Info = 0,
    Success = 1,
    Warning = 2,
    Achievement = 3
}
