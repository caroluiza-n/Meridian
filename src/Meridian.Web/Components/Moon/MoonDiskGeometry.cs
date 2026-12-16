using System.Globalization;

namespace Meridian.Web.Components.Moon;

/// <summary>
/// Builds the SVG outline of the lit part of the Moon's disk, in a 100 x 100 view box.
/// </summary>
/// <remarks>
/// The lit part is bounded by the disk edge on one side and by the terminator on the other.
/// Seen from the Earth, the terminator is half of an ellipse whose horizontal half-width is
/// r * |2k - 1|, where k is the illuminated fraction: a straight line at the quarters (k = 0.5),
/// the disk edge itself at New and Full Moon. This drawing is for the Northern Hemisphere view,
/// where a waxing Moon is lit on the right.
/// </remarks>
public static class MoonDiskGeometry
{
    private const double Center = 50;
    private const double Radius = 50;

    /// <summary>Returns the SVG path data of the lit area, or an empty string at New Moon.</summary>
    public static string LitPath(double illuminatedFraction, bool isWaxing)
    {
        double k = Math.Clamp(illuminatedFraction, 0, 1);
        if (k < 0.001)
        {
            return string.Empty;
        }

        double terminatorHalfWidth = Radius * Math.Abs(2 * k - 1);
        double top = Center - Radius;
        double bottom = Center + Radius;

        // Start at the top, go down along the lit limb (right side when waxing),
        // then come back up along the terminator. A gibbous Moon's terminator bulges into the
        // dark side; a crescent's bulges into the lit side.
        int limbSweep = isWaxing ? 1 : 0;
        bool gibbous = k > 0.5;
        int terminatorSweep = gibbous == isWaxing ? 1 : 0;

        return string.Create(CultureInfo.InvariantCulture,
            $"M {Center} {top} A {Radius} {Radius} 0 0 {limbSweep} {Center} {bottom} " +
            $"A {terminatorHalfWidth:0.###} {Radius} 0 0 {terminatorSweep} {Center} {top} Z");
    }
}
