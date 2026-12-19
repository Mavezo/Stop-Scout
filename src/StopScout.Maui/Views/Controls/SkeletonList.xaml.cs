namespace StopScout.Maui.Views.Controls;

/// <summary>Placeholder rows that breathe while the real ones load.</summary>
public partial class SkeletonList : ContentView
{
    private CancellationTokenSource? _pulse;

    public SkeletonList()
    {
        InitializeComponent();
        Loaded += (_, _) => UpdatePulse();
        Unloaded += (_, _) => StopPulse();
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsVisible) && IsLoaded)
        {
            UpdatePulse();
        }
    }

    private void UpdatePulse()
    {
        StopPulse();
        if (IsVisible)
        {
            _pulse = new CancellationTokenSource();
            _ = Rows.PulseAsync(lowest: 0.45, _pulse.Token);
        }
    }

    private void StopPulse()
    {
        _pulse?.Cancel();
        _pulse?.Dispose();
        _pulse = null;
        Rows.CancelAnimations();
    }
}
