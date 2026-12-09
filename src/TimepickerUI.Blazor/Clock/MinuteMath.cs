namespace TimepickerUI.Blazor.Clock;

internal static class MinuteMath
{
    public static int AngleToIndex(double angle) => (int)Math.Round(angle / 6) % 60;

    public static string IndexToValue(int index) => index.ToString("D2");

    public static double IndexToAngle(int index) => index % 60 * 6;
}
