namespace BeerCounter.App.Services;

public sealed class AppNavigator : IAppNavigator
{
    public void ShowMainShell()
    {
        ((App)Application.Current!).ShowMainShell();
    }

    public void ShowLoginPage()
    {
        ((App)Application.Current!).ShowLoginPage();
    }
}
