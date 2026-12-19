namespace StopScout.Maui.Views.Controls;

/// <summary>
/// Keeps page headers below the Android status bar from the very first frame.
/// <c>SafeAreaEdges</c> applies the same inset only after the first layout, which makes the header jump.
/// </summary>
public sealed class StatusBarSpacer : ContentView
{
    public StatusBarSpacer()
    {
        HeightRequest = GetStatusBarHeight();
    }

    private static double GetStatusBarHeight()
    {
#if ANDROID
        var resources = Android.App.Application.Context.Resources!;
        var id = resources.GetIdentifier("status_bar_height", "dimen", "android");
        return id > 0 ? resources.GetDimensionPixelSize(id) / resources.DisplayMetrics!.Density : 0;
#else
        return 0;
#endif
    }
}
