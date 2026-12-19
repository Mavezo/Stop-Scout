using CommunityToolkit.Mvvm.ComponentModel;

namespace StopScout.Maui.Models;

/// <summary>One option of a single-choice chip row.</summary>
public sealed partial class ChipItem(string text, int value) : ObservableObject
{
    public string Text { get; } = text;

    public int Value { get; } = value;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}
