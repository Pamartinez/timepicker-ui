namespace TimepickerUI.Blazor.Clock;

internal static class AngleMath
{
    public static double NormalizeAngle(double angle)
    {
        var normalized = angle % 360;
        if (normalized < 0) normalized += 360;
        return normalized;
    }

    public static double CalculateRawAngle(double pointerX, double pointerY, double centerX, double centerY)
    {
        var deltaX = pointerX - centerX;
        var deltaY = pointerY - centerY;
        var radians = Math.Atan2(deltaY, deltaX);
        var degrees = radians * 180 / Math.PI + 90;
        return NormalizeAngle(degrees);
    }

    public static double SnapToIncrement(double angle, double increment)
    {
        var snapped = Math.Round(angle / increment) * increment;
        return NormalizeAngle(snapped);
    }

    public static double CalculateDistance(double pointerX, double pointerY, double centerX, double centerY)
    {
        var dx = pointerX - centerX;
        var dy = pointerY - centerY;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public static bool IsInnerCircle(double distance, double radius) => distance < radius * 0.75;

    public static double CalculateShortestPath(double currentAngle, double targetAngle)
    {
        var currentNormalized = NormalizeAngle(currentAngle);
        var targetNormalized = NormalizeAngle(targetAngle);

        var diff = targetNormalized - currentNormalized;
        var diffCW = diff >= 0 ? diff : diff + 360;
        var diffCCW = diff <= 0 ? diff : diff - 360;

        var shortestDiff = Math.Abs(diffCW) < Math.Abs(diffCCW) ? diffCW : diffCCW;
        return currentAngle + shortestDiff;
    }
}
