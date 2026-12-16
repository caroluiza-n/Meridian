namespace Meridian.Core.Time;

/// <summary>Provides the time zone of the person using the app, used to show local times and calendar days.</summary>
public interface IUserTimeZoneProvider
{
    /// <summary>Returns the user's time zone, or <see cref="TimeZoneInfo.Utc"/> when it cannot be determined.</summary>
    Task<TimeZoneInfo> GetTimeZoneAsync(CancellationToken cancellationToken = default);
}
