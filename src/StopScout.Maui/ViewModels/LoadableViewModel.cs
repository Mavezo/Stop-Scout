using CommunityToolkit.Mvvm.ComponentModel;
using StopScout.Application;
using StopScout.Maui.Models;

namespace StopScout.Maui.ViewModels;

/// <summary>Shared loading, content and error states of a screen backed by a remote source.</summary>
public abstract partial class LoadableViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoading), nameof(HasContent), nameof(HasError))]
    public partial ViewState State { get; private set; } = ViewState.Loading;

    /// <summary>Bound to the pull-to-refresh indicator.</summary>
    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    [ObservableProperty]
    public partial string ErrorTitle { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorAdvice { get; private set; } = string.Empty;

    /// <summary>Shown above content that could not be refreshed.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNotice))]
    public partial string Notice { get; private set; } = string.Empty;

    public bool IsLoading => State == ViewState.Loading;

    public bool HasContent => State == ViewState.Content;

    public bool HasError => State == ViewState.Error;

    public bool HasNotice => Notice.Length > 0;

    protected void ShowLoading()
    {
        Notice = string.Empty;
        State = ViewState.Loading;
    }

    protected void ShowContent()
    {
        Notice = string.Empty;
        State = ViewState.Content;
    }

    /// <summary>Keeps content that is already on screen; otherwise replaces the screen with the error.</summary>
    protected void ShowError(DataSourceError error, string staleNotice)
    {
        if (HasContent)
        {
            Notice = $"{ErrorText.Title(error)}. {staleNotice}";
            return;
        }

        ErrorTitle = ErrorText.Title(error);
        ErrorAdvice = ErrorText.Advice(error);
        State = ViewState.Error;
    }
}
