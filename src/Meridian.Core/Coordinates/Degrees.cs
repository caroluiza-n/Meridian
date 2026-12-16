namespace Meridian.Core.Coordinates;

/// <summary>
/// Trigonometry on angles given in degrees. Astronomical formulas are published in degrees,
/// while <see cref="Math"/> works in radians; the conversion happens here, in one visible place.
/// </summary>
internal static class Degrees
{
    private const double RadiansPerDegree = Math.PI / 180.0;

    public static double Sin(double angleDeg) => Math.Sin(angleDeg * RadiansPerDegree);

    public static double Cos(double angleDeg) => Math.Cos(angleDeg * RadiansPerDegree);

    /// <summary>Brings an angle into the range [0, 360).</summary>
    public static double Normalize(double angleDeg)
    {
        double normalized = angleDeg % 360.0;
        return normalized < 0 ? normalized + 360.0 : normalized;
    }
}
