using StopScout.Domain.ValueObjects;

namespace StopScout.Maui.Views.Controls;

/// <summary>
/// Coloured delay pill with a looping opacity pulse for major delays.
/// Without a <see cref="Status"/> the departure is not tracked and the pill says it follows the timetable.
/// </summary>
public partial class DelayHighlightView : ContentView
{
    private const string TimetableText = "Rozkład";

    public static readonly BindableProperty StatusProperty = BindableProperty.Create(
        nameof(Status),
        typeof(DelayStatus),
        typeof(DelayHighlightView),
        propertyChanged: (bindable, _, _) => ((DelayHighlightView)bindable).ApplyStatus());

    private CancellationTokenSource? _pulse;

    public DelayHighlightView()
    {
        InitializeComponent();
        ApplyStatus();
        Loaded += (_, _) => ApplyStatus();
        Unloaded += (_, _) => StopPulse();
    }

    public DelayStatus? Status
    {
        get => (DelayStatus?)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    private void ApplyStatus()
    {
        var colorKey = Status?.Category switch
        {
            DelayCategory.OnTime => "DelayOnTime",
            DelayCategory.Minor => "DelayMinor",
            DelayCategory.Major => "DelayMajor",
            _ => "DelayUnknown"
        };

        DelayLabel.Text = Status?.DisplayText ?? TimetableText;
        DelayLabel.SetAppThemeColor(Label.TextColorProperty, Resource(colorKey), Resource(colorKey + "Dark"));
        Pill.SetAppThemeColor(BackgroundColorProperty, Resource(colorKey + "Tint"), Resource(colorKey + "TintDark"));

        StopPulse();
        if (IsLoaded && Status is { ShouldAnimate: true })
        {
            _pulse = new CancellationTokenSource();
            _ = DelayLabel.PulseAsync(lowest: 0.2, _pulse.Token);
        }
    }

    private void StopPulse()
    {
        _pulse?.Cancel();
        _pulse?.Dispose();
        _pulse = null;
        DelayLabel.CancelAnimations();
        DelayLabel.Opacity = 1;
    }

    private static Color Resource(string key) =>
        Microsoft.Maui.Controls.Application.Current!.Resources.TryGetValue(key, out var color)
            ? (Color)color
            : throw new KeyNotFoundException(key);
}
