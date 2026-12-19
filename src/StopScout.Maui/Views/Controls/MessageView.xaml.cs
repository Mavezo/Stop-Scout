using System.Windows.Input;

namespace StopScout.Maui.Views.Controls;

/// <summary>Illustrated empty, error or placeholder state with an optional action.</summary>
public partial class MessageView : ContentView
{
    public static readonly BindableProperty IllustrationProperty =
        BindableProperty.Create(nameof(Illustration), typeof(ImageSource), typeof(MessageView));

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(MessageView), string.Empty);

    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(MessageView), string.Empty);

    public static readonly BindableProperty ActionTextProperty =
        BindableProperty.Create(nameof(ActionText), typeof(string), typeof(MessageView), string.Empty);

    public static readonly BindableProperty ActionProperty = BindableProperty.Create(
        nameof(Action),
        typeof(ICommand),
        typeof(MessageView),
        propertyChanged: (bindable, _, action) => ((MessageView)bindable).ActionButton.IsVisible = action is not null);

    public MessageView()
    {
        InitializeComponent();
    }

    public ImageSource? Illustration
    {
        get => (ImageSource?)GetValue(IllustrationProperty);
        set => SetValue(IllustrationProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string ActionText
    {
        get => (string)GetValue(ActionTextProperty);
        set => SetValue(ActionTextProperty, value);
    }

    public ICommand? Action
    {
        get => (ICommand?)GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }
}
