namespace TimepickerUI.Blazor;

public enum TimePickerClockType
{
    TwelveHour,
    TwentyFourHour
}

public enum TimePickerTheme
{
    Basic,
    Crane,
    CraneStraight,
    M2,
    M3Green,
    Dark,
    Glassmorphic,
    Pastel,
    Ai,
    Cyberpunk,
    Blueprint,
    BlueprintDark
}

internal static class EnumExtensions
{
    public static string ToDataThemeValue(this TimePickerTheme theme) => theme switch
    {
        TimePickerTheme.Basic => "basic",
        TimePickerTheme.Crane => "crane",
        TimePickerTheme.CraneStraight => "crane-straight",
        TimePickerTheme.M2 => "m2",
        TimePickerTheme.M3Green => "m3-green",
        TimePickerTheme.Dark => "dark",
        TimePickerTheme.Glassmorphic => "glassmorphic",
        TimePickerTheme.Pastel => "pastel",
        TimePickerTheme.Ai => "ai",
        TimePickerTheme.Cyberpunk => "cyberpunk",
        TimePickerTheme.Blueprint => "blueprint",
        TimePickerTheme.BlueprintDark => "blueprint-dark",
        _ => "basic"
    };

    public static bool Is24h(this TimePickerClockType clockType) =>
        clockType == TimePickerClockType.TwentyFourHour;
}
