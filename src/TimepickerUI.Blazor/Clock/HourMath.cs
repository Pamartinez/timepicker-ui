namespace TimepickerUI.Blazor.Clock;

internal static class HourMath
{
    public static int AngleToIndex(double angle, bool is24h, bool isInnerCircle)
    {
        var baseIndex = (int)Math.Round(angle / 30) % 12;

        if (is24h)
        {
            if (isInnerCircle)
            {
                var hour = baseIndex + 12;
                return hour == 12 ? 0 : hour;
            }

            return baseIndex == 0 ? 12 : baseIndex;
        }

        return baseIndex == 0 ? 12 : baseIndex;
    }

    public static string IndexToValue(int index, bool is24h)
    {
        if (is24h)
        {
            return index.ToString("D2");
        }

        var hour = index;
        if (hour == 0) hour = 12;
        if (hour > 12) hour -= 12;

        return hour.ToString("D2");
    }

    public static double IndexToAngle(int index, bool is24h)
    {
        if (is24h)
        {
            if (index >= 12)
            {
                return (index - 12) % 12 * 30;
            }

            return index % 12 * 30;
        }

        var hour = index == 0 ? 12 : index;
        return hour % 12 * 30;
    }
}
