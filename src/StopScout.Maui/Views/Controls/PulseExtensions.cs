using System.Diagnostics;

namespace StopScout.Maui.Views.Controls;

public static class PulseExtensions
{
    private const uint HalfPeriod = 700;

    /// <summary>Fades the element out and in until cancelled, then restores it.</summary>
    public static async Task PulseAsync(this VisualElement element, double lowest, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var started = Stopwatch.GetTimestamp();
            await element.FadeToAsync(lowest, HalfPeriod, Easing.SinInOut);

            // With system animations switched off fades finish at once, and looping would freeze the UI thread.
            if (Stopwatch.GetElapsedTime(started).TotalMilliseconds < HalfPeriod / 2)
            {
                break;
            }

            if (!cancellationToken.IsCancellationRequested)
            {
                await element.FadeToAsync(1, HalfPeriod, Easing.SinInOut);
            }
        }

        element.Opacity = 1;
    }
}
