namespace TimepickerUI.Blazor;

public sealed record OpenEventData
{
    public string Hour { get; init; } = string.Empty;
    public string Minutes { get; init; } = string.Empty;
    public string? Type { get; init; }
    public double? DegreesHours { get; init; }
    public double? DegreesMinutes { get; init; }
}

public sealed record ConfirmEventData
{
    public string Hour { get; init; } = string.Empty;
    public string Minutes { get; init; } = string.Empty;
    public string? Type { get; init; }
}

public sealed record UpdateEventData
{
    public string Hour { get; init; } = string.Empty;
    public string Minutes { get; init; } = string.Empty;
    public string? Type { get; init; }
}

public sealed record SelectHourEventData
{
    public string Hour { get; init; } = string.Empty;
}

public sealed record SelectMinuteEventData
{
    public string Minutes { get; init; } = string.Empty;
}

public sealed record ErrorEventData
{
    public string Error { get; init; } = string.Empty;
}
