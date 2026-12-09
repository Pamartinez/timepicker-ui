namespace TimepickerUI.Blazor;

public sealed record TimePickerValue
{
    public string Hour { get; init; } = string.Empty;
    public string Minutes { get; init; } = string.Empty;
    public string? Type { get; init; }
    public string Time { get; init; } = string.Empty;
    public double? DegreesHours { get; init; }
    public double? DegreesMinutes { get; init; }
}
