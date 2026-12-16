using Meridian.Core.Time;
using Microsoft.JSInterop;

namespace Meridian.Web.Integrations.Browser;

/// <summary>Reads the time zone from the user's browser through JS interop.</summary>
/// <remarks>Only works after the component is interactive (in OnAfterRenderAsync), not during prerendering.</remarks>
public sealed class BrowserTimeZoneProvider(IJSRuntime jsRuntime, ILogger<BrowserTimeZoneProvider> logger)
    : IUserTimeZoneProvider
{
    private const string ModulePath = "./js/browser-time-zone.js";

    public async Task<TimeZoneInfo> GetTimeZoneAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var module = await jsRuntime.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
            string timeZoneId = await module.InvokeAsync<string>("getTimeZoneId", cancellationToken);

            if (TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone))
            {
                return timeZone;
            }

            logger.LogWarning("Unknown browser time zone {TimeZoneId}; falling back to UTC.", timeZoneId);
        }
        catch (JSException exception)
        {
            logger.LogWarning(exception, "Could not read the browser time zone; falling back to UTC.");
        }

        return TimeZoneInfo.Utc;
    }
}
