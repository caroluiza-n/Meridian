namespace Meridian.Core.Time;

/// <summary>
/// A Julian Date: a continuous count of days since noon UTC on 1 January 4713 BC (Julian calendar).
/// Astronomical formulas use it so that the time between two instants is a plain subtraction.
/// </summary>
/// <remarks>
/// Meeus, Astronomical Algorithms, 2nd ed., chapter 7.
/// <see cref="DateTimeOffset"/> always uses the proleptic Gregorian calendar, so the Gregorian branch
/// of the algorithm is applied to every date, including those before the 1582 calendar reform.
/// </remarks>
/// <param name="Value">The Julian Date, in days.</param>
public readonly record struct JulianDate(double Value)
{
    /// <summary>Converts an instant to its Julian Date. The offset is removed by converting to UTC first.</summary>
    /// <remarks>Meeus, chapter 7, formula 7.1.</remarks>
    public static JulianDate FromDateTimeOffset(DateTimeOffset instant)
    {
        var utc = instant.UtcDateTime;

        int year = utc.Year;
        int month = utc.Month;
        double day = utc.Day + (double)utc.TimeOfDay.Ticks / TimeSpan.TicksPerDay;

        // January and February count as months 13 and 14 of the previous year,
        // which moves the leap day to the end of the counting year.
        if (month <= 2)
        {
            year -= 1;
            month += 12;
        }

        // Gregorian calendar correction: skips the century years that are not leap years.
        int a = year / 100;
        int b = 2 - a + a / 4;

        double jd = Math.Floor(365.25 * (year + 4716))
            + Math.Floor(30.6001 * (month + 1))
            + day + b - 1524.5;

        return new JulianDate(jd);
    }

    /// <summary>Converts this Julian Date back to an instant in UTC.</summary>
    /// <remarks>Meeus, chapter 7, "Calculation of the calendar date from the JD", Gregorian branch.</remarks>
    public DateTimeOffset ToDateTimeOffset()
    {
        double shifted = Value + 0.5;
        double z = Math.Floor(shifted);
        double fractionOfDay = shifted - z;

        double alpha = Math.Floor((z - 1867216.25) / 36524.25);
        double a = z + 1 + alpha - Math.Floor(alpha / 4);
        double b = a + 1524;
        double c = Math.Floor((b - 122.1) / 365.25);
        double d = Math.Floor(365.25 * c);
        double e = Math.Floor((b - d) / 30.6001);

        int day = (int)(b - d - Math.Floor(30.6001 * e));
        int month = (int)(e < 14 ? e - 1 : e - 13);
        int year = (int)(month > 2 ? c - 4716 : c - 4715);

        var midnight = new DateTimeOffset(year, month, day, 0, 0, 0, TimeSpan.Zero);
        return midnight.AddTicks((long)Math.Round(fractionOfDay * TimeSpan.TicksPerDay));
    }
}
