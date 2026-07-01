using CommunityToolkit.Mvvm.ComponentModel;

namespace BeerCounter.App.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasStatusMessage))]
    public partial string? StatusMessage { get; set; }

    public bool IsNotBusy => !IsBusy;

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    protected void ClearStatus()
    {
        StatusMessage = null;
    }

    protected void ShowError(string message)
    {
        StatusMessage = message;
    }
}
