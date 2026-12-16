using System.Globalization;
using Meridian.Core.Moon;

namespace Meridian.Web.Components.Moon;

/// <summary>Turns Moon phase values into the text shown on screen.</summary>
public static class MoonPhaseDisplay
{
    // App text is in English, whatever the server culture is.
    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("en-US");

    public static string Name(MoonPhaseName phase) => phase switch
    {
        MoonPhaseName.NewMoon => "New Moon",
        MoonPhaseName.WaxingCrescent => "Waxing Crescent",
        MoonPhaseName.FirstQuarter => "First Quarter",
        MoonPhaseName.WaxingGibbous => "Waxing Gibbous",
        MoonPhaseName.FullMoon => "Full Moon",
        MoonPhaseName.WaningGibbous => "Waning Gibbous",
        MoonPhaseName.LastQuarter => "Last Quarter",
        MoonPhaseName.WaningCrescent => "Waning Crescent",
        _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, null),
    };

    public static string Name(MoonPhaseKind kind) => kind switch
    {
        MoonPhaseKind.NewMoon => "New Moon",
        MoonPhaseKind.FirstQuarter => "First Quarter",
        MoonPhaseKind.FullMoon => "Full Moon",
        MoonPhaseKind.LastQuarter => "Last Quarter",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    // One plain sentence per phase, for people who are new to astronomy.
    public static string Explanation(MoonPhaseName phase) => phase switch
    {
        MoonPhaseName.NewMoon => "The Moon is between us and the Sun, so its lit side faces away from Earth.",
        MoonPhaseName.WaxingCrescent => "Less than half lit and growing each night. Look west in the evening, after sunset.",
        MoonPhaseName.FirstQuarter => "Half of the disk is lit. It is high in the sky at sunset.",
        MoonPhaseName.WaxingGibbous => "More than half lit and still growing. Visible from afternoon until after midnight.",
        MoonPhaseName.FullMoon => "The Earth is between the Sun and the Moon: the whole disk is lit, all night long.",
        MoonPhaseName.WaningGibbous => "Shrinking after the Full Moon. It rises in the evening and stays up until morning.",
        MoonPhaseName.LastQuarter => "Half lit again, the other half. Best seen after midnight and at dawn.",
        MoonPhaseName.WaningCrescent => "Less than half lit and shrinking. Look east before dawn.",
        _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, null),
    };

    // Whole percent: the calculation is accurate to about 1 percentage point.
    public static string Percent(double fraction) => fraction.ToString("P0", DisplayCulture);

    public static string Days(double days) => days.ToString("0.0", DisplayCulture);

    public static string Trend(bool isWaxing) => isWaxing ? "Waxing" : "Waning";

    public static string LongDate(DateTimeOffset utcInstant, TimeZoneInfo timeZone) =>
        TimeZoneInfo.ConvertTime(utcInstant, timeZone).ToString("dddd, MMMM d", DisplayCulture);

    // Minutes only: phase instants are accurate to about 1 minute.
    public static string LocalTime(DateTimeOffset utcInstant, TimeZoneInfo timeZone) =>
        TimeZoneInfo.ConvertTime(utcInstant, timeZone).ToString("ddd, MMM d · HH:mm", DisplayCulture);

    public static string Countdown(DateTimeOffset now, DateTimeOffset utcInstant)
    {
        var remaining = utcInstant - now;
        if (remaining.TotalHours < 1)
        {
            return "within the hour";
        }

        if (remaining.TotalHours < 48)
        {
            int hours = (int)Math.Round(remaining.TotalHours);
            return $"in {hours} hours";
        }

        int days = (int)Math.Round(remaining.TotalDays);
        return $"in {days} days";
    }
}
