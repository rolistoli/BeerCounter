using BeerCounter.App.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeerCounter.App.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly BeerCounterApiClient _apiClient;
    private readonly AppSession _session;
    private readonly IAppNavigator _navigator;
    private bool _sessionChecked;

    [ObservableProperty]
    public partial string? Username { get; set; }

    [ObservableProperty]
    public partial string? Password { get; set; }

    [ObservableProperty]
    public partial string ApiBaseUrl { get; set; }

    public LoginViewModel(
        BeerCounterApiClient apiClient,
        AppSession session,
        IAppNavigator navigator)
    {
        _apiClient = apiClient;
        _session = session;
        _navigator = navigator;
        ApiBaseUrl = ApiDefaults.BaseUrl;
    }

    [RelayCommand]
    private async Task AppearingAsync()
    {
        if (_sessionChecked)
        {
            return;
        }

        _sessionChecked = true;

        await _session.LoadAsync();
        Username = _session.Username;
        ApiBaseUrl = _session.BaseUrl;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy || !ValidateInputs())
        {
            return;
        }

        IsBusy = true;
        ClearStatus();

        try
        {
            var result = await _apiClient.LoginAsync(
                Username!.Trim(),
                Password!,
                AppSession.NormalizeBaseUrl(ApiBaseUrl));

            if (!result.IsSuccess || result.Value is null)
            {
                ShowError(result.ErrorMessage ?? "Nao foi possivel entrar.");
                return;
            }

            await _session.SignInAsync(result.Value.Username, result.Value.Token, _session.BaseUrl);
            _navigator.ShowMainShell();
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel contactar a API. {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (IsBusy || !ValidateInputs())
        {
            return;
        }

        IsBusy = true;
        ClearStatus();

        try
        {
            var username = Username!.Trim();
            var password = Password!;
            var apiBaseUrl = AppSession.NormalizeBaseUrl(ApiBaseUrl);

            var registerResult = await _apiClient.RegisterAsync(username, password, apiBaseUrl);

            if (!registerResult.IsSuccess)
            {
                ShowError(registerResult.ErrorMessage ?? "Nao foi possivel criar a conta.");
                return;
            }

            var loginResult = await _apiClient.LoginAsync(username, password, _session.BaseUrl);

            if (!loginResult.IsSuccess || loginResult.Value is null)
            {
                ShowError(loginResult.ErrorMessage ?? "Conta criada, mas nao foi possivel entrar.");
                return;
            }

            await _session.SignInAsync(loginResult.Value.Username, loginResult.Value.Token, _session.BaseUrl);
            _navigator.ShowMainShell();
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel contactar a API. {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool ValidateInputs()
    {
        Username = Username?.Trim();

        if (string.IsNullOrWhiteSpace(Username))
        {
            ShowError("Indica o teu utilizador.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowError("Indica a password.");
            return false;
        }

        ClearStatus();
        return true;
    }
}
