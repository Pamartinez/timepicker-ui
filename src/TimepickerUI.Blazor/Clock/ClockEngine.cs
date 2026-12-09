namespace TimepickerUI.Blazor.Clock;

internal enum ClockMode
{
    Hours,
    Minutes
}

internal readonly record struct EngineInput(
    double PointerX,
    double PointerY,
    double CenterX,
    double CenterY,
    double ClockRadius,
    ClockMode Mode,
    bool Is24h,
    int IncrementHours,
    int IncrementMinutes,
    bool SmoothHourSnap);

internal readonly record struct EngineOutput(
    double Angle,
    string Value,
    int Index,
    bool IsInnerCircle);

internal static class ClockEngine
{
    public static EngineOutput ProcessPointerInput(EngineInput input)
    {
        var rawAngle = AngleMath.CalculateRawAngle(input.PointerX, input.PointerY, input.CenterX, input.CenterY);
        return input.Mode == ClockMode.Hours ? ProcessHours(rawAngle, input) : ProcessMinutes(rawAngle, input);
    }

    private static EngineOutput ProcessHours(double rawAngle, EngineInput input)
    {
        double workingAngle;
        if (input.SmoothHourSnap)
        {
            workingAngle = rawAngle;
        }
        else
        {
            var increment = input.IncrementHours * 30;
            workingAngle = AngleMath.SnapToIncrement(rawAngle, increment);
        }

        var distance = AngleMath.CalculateDistance(input.PointerX, input.PointerY, input.CenterX, input.CenterY);
        var isInner = input.Is24h && AngleMath.IsInnerCircle(distance, input.ClockRadius);

        var index = HourMath.AngleToIndex(workingAngle, input.Is24h, isInner);
        var value = HourMath.IndexToValue(index, input.Is24h);

        var finalAngle = input.SmoothHourSnap ? rawAngle : HourMath.IndexToAngle(index, input.Is24h);

        return new EngineOutput(finalAngle, value, index, isInner);
    }

    private static EngineOutput ProcessMinutes(double rawAngle, EngineInput input)
    {
        var increment = input.IncrementMinutes * 6;
        var snappedAngle = AngleMath.SnapToIncrement(rawAngle, increment);

        var index = MinuteMath.AngleToIndex(snappedAngle);
        var value = MinuteMath.IndexToValue(index);
        var finalAngle = MinuteMath.IndexToAngle(index);

        return new EngineOutput(finalAngle, value, index, false);
    }

    public static double ValueToAngle(string value, ClockMode mode, bool is24h)
    {
        var numValue = int.TryParse(value, out var parsed) ? parsed : 0;
        return mode == ClockMode.Hours
            ? HourMath.IndexToAngle(numValue, is24h)
            : MinuteMath.IndexToAngle(numValue);
    }
}
