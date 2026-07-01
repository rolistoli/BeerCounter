namespace BeerCounter.App.Services;

public sealed class DialogService : IDialogService
{
    public Task AlertAsync(string title, string message, string cancel)
    {
        var page = CurrentPage;

        return page is null
            ? Task.CompletedTask
            : page.DisplayAlertAsync(title, message, cancel);
    }

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        var page = CurrentPage;

        return page is null
            ? Task.FromResult(false)
            : page.DisplayAlertAsync(title, message, accept, cancel);
    }

    private static Page? CurrentPage => Application.Current?.Windows.FirstOrDefault()?.Page;
}
