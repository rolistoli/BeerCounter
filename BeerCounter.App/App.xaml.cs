using Microsoft.Extensions.DependencyInjection;
using BeerCounter.App.Services;

namespace BeerCounter.App;

public partial class App : Application
{
    public App(IServiceProvider services)
    {
        Services = services;
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    public static IServiceProvider Services { get; private set; } = null!;

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(CreateLoadingPage());

        _ = InitializeStartupAsync(window);

        return window;
    }

    public void ShowMainShell()
    {
        Windows[0].Page = new AppShell();
    }

    public void ShowLoginPage()
    {
        Windows[0].Page = new NavigationPage(Services.GetRequiredService<Views.LoginPage>());
    }

    private static async Task InitializeStartupAsync(Window window)
    {
        try
        {
            var session = Services.GetRequiredService<AppSession>();

            await session.LoadAsync();

            window.Page = session.IsAuthenticated
                ? new AppShell()
                : new NavigationPage(Services.GetRequiredService<Views.LoginPage>());
        }
        catch
        {
            window.Page = new NavigationPage(Services.GetRequiredService<Views.LoginPage>());
        }
    }

    private static Page CreateLoadingPage()
    {
        return new ContentPage
        {
            Content = new Grid
            {
                Children =
                {
                    new ActivityIndicator
                    {
                        IsRunning = true,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        };
    }
}
