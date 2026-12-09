
using Microsoft.JSInterop;

namespace BookItLite.Services;

//This class is responsible for managing the user's time zone information and converting between local and UTC times.
public class TimeZoneService
{
    // The IJSRuntime instance is used to interact with JavaScript code in the browser.
    private readonly IJSRuntime _js;

    // The UserTimeZone property holds the user's time zone information, initialized to UTC by default.
    public TimeZoneInfo UserTimeZone { get; private set; } =
        TimeZoneInfo.Utc;

    // The constructor takes an IJSRuntime instance as a parameter and assigns it to the _js field.
    public TimeZoneService(IJSRuntime js)
    {
        _js = js;
    }

    // The InitializeAsync method retrieves the user's time zone from JavaScript and sets the UserTimeZone property accordingly.
    public async Task InitializeAsync()
    {
        try
        {
            var timeZoneId = await _js.InvokeAsync<string>(
                "window.bookItTimeZone.get");

            UserTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            UserTimeZone = TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            UserTimeZone = TimeZoneInfo.Utc;
        }
    }

    // The ToUtc method converts a local DateTime to UTC based on the user's time zone.
    public DateTime ToUtc(DateTime localDateTime)
    {
        var unspecified = DateTime.SpecifyKind(
            localDateTime,
            DateTimeKind.Unspecified);

        return TimeZoneInfo.ConvertTimeToUtc(
            unspecified,
            UserTimeZone);
    }

    // The ToLocal method converts a UTC DateTime to the user's local time based on their time zone.
    public DateTime ToLocal(DateTime utcDateTime)
    {
        var utc = DateTime.SpecifyKind(
            utcDateTime,
            DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(
            utc,
            UserTimeZone);
    }
}
