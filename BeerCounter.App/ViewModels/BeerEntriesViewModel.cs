using System.Net;
using BeerCounter.App.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeerCounter.App.ViewModels;

public partial class BeerEntriesViewModel : BaseViewModel
{
    private readonly BeerCounterApiClient _apiClient;
    private readonly AppSession _session;
    private readonly IAppNavigator _navigator;
    private readonly IDialogService _dialogs;

    [ObservableProperty]
    public partial double BeerButtonScale { get; set; }

    [ObservableProperty]
    public partial double BeerButtonOpacity { get; set; }

    [ObservableProperty]
    public partial double BeerImageOpacity { get; set; }

    [ObservableProperty]
    public partial double BeerImageScale { get; set; }

    [ObservableProperty]
    public partial double FlyingBeerOpacity { get; set; }

    [ObservableProperty]
    public partial double FlyingBeerScale { get; set; }

    [ObservableProperty]
    public partial double FlyingBeerRotation { get; set; }

    [ObservableProperty]
    public partial double FlyingBeerTranslationX { get; set; }

    [ObservableProperty]
    public partial double FlyingBeerTranslationY { get; set; }

    [ObservableProperty]
    public partial double DrinkerOpacity { get; set; }

    [ObservableProperty]
    public partial double DrinkerScale { get; set; }

    [ObservableProperty]
    public partial double DrinkerRotation { get; set; }

    [ObservableProperty]
    public partial double DrinkerTranslationX { get; set; }

    [ObservableProperty]
    public partial double DrinkerTranslationY { get; set; }

    [ObservableProperty]
    public partial double BellyPulseOpacity { get; set; }

    [ObservableProperty]
    public partial double BellyPulseScale { get; set; }

    [ObservableProperty]
    public partial double BurpBubbleOpacity { get; set; }

    [ObservableProperty]
    public partial double BurpBubbleScale { get; set; }

    [ObservableProperty]
    public partial double BurpBubbleTranslationX { get; set; }

    [ObservableProperty]
    public partial double BurpBubbleTranslationY { get; set; }

    public BeerEntriesViewModel(
        BeerCounterApiClient apiClient,
        AppSession session,
        IAppNavigator navigator,
        IDialogService dialogs)
    {
        _apiClient = apiClient;
        _session = session;
        _navigator = navigator;
        _dialogs = dialogs;
        ResetAnimationState();
    }

    [RelayCommand]
    private async Task AddBeerAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        BeerButtonOpacity = 0.74;
        ClearStatus();

        try
        {
            await AnimateDrinkAsync();

            var result = await _apiClient.CreateBeerEntryAsync(1);

            if (!result.IsSuccess)
            {
                await HandleFailureAsync(result.StatusCode, result.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel apontar a cerveja. {ex.Message}");
        }
        finally
        {
            BeerButtonOpacity = 1;
            ResetAnimationState();
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Refresh()
    {
        ClearStatus();
        IsRefreshing = false;
    }

    private async Task HandleFailureAsync(HttpStatusCode statusCode, string? message)
    {
        if (statusCode == HttpStatusCode.Unauthorized)
        {
            _session.SignOut();
            await _dialogs.AlertAsync("Sessao terminada", "Volta a entrar para continuar.", "OK");
            _navigator.ShowLoginPage();
            return;
        }

        ShowError(message ?? "Nao foi possivel contactar a API.");
    }

    private async Task AnimateDrinkAsync()
    {
        ResetAnimationState();

        await Task.WhenAll(
            TweenAsync(BeerButtonScale, 1.06, 130, value => BeerButtonScale = value, CubicOut),
            TweenAsync(BeerImageScale, 1.08, 130, value => BeerImageScale = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(DrinkerOpacity, 1, 180, value => DrinkerOpacity = value, CubicOut),
            TweenAsync(DrinkerScale, 1, 280, value => DrinkerScale = value, SpringOut),
            TweenAsync(DrinkerTranslationX, 78, 280, value => DrinkerTranslationX = value, CubicOut));

        FlyingBeerOpacity = 1;
        BeerImageOpacity = 0;

        await Task.WhenAll(
            TweenAsync(BeerButtonScale, 0.9, 180, value => BeerButtonScale = value, CubicInOut),
            TweenAsync(FlyingBeerScale, 1.08, 180, value => FlyingBeerScale = value, CubicOut),
            TweenAsync(FlyingBeerRotation, -10, 180, value => FlyingBeerRotation = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(FlyingBeerTranslationX, 86, 420, value => FlyingBeerTranslationX = value, CubicInOut),
            TweenAsync(FlyingBeerTranslationY, -126, 420, value => FlyingBeerTranslationY = value, CubicInOut),
            TweenAsync(FlyingBeerScale, 0.55, 420, value => FlyingBeerScale = value, CubicInOut),
            TweenAsync(FlyingBeerRotation, 24, 420, value => FlyingBeerRotation = value, CubicInOut),
            TweenAsync(DrinkerRotation, -4, 360, value => DrinkerRotation = value, CubicInOut));

        await Task.WhenAll(
            TweenAsync(FlyingBeerTranslationX, 118, 220, value => FlyingBeerTranslationX = value, CubicIn),
            TweenAsync(FlyingBeerTranslationY, -144, 220, value => FlyingBeerTranslationY = value, CubicIn),
            TweenAsync(FlyingBeerScale, 0.08, 220, value => FlyingBeerScale = value, CubicIn),
            TweenAsync(FlyingBeerOpacity, 0, 160, value => FlyingBeerOpacity = value, CubicIn),
            TweenAsync(DrinkerScale, 1.08, 220, value => DrinkerScale = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(BellyPulseOpacity, 0.28, 90, value => BellyPulseOpacity = value, CubicOut),
            TweenAsync(BellyPulseScale, 1.18, 190, value => BellyPulseScale = value, CubicOut),
            TweenAsync(DrinkerTranslationY, -6, 180, value => DrinkerTranslationY = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(BellyPulseOpacity, 0, 190, value => BellyPulseOpacity = value, CubicIn),
            TweenAsync(BellyPulseScale, 1.45, 190, value => BellyPulseScale = value, CubicIn),
            TweenAsync(DrinkerScale, 1.02, 190, value => DrinkerScale = value, BounceOut));

        await Task.WhenAll(
            TweenAsync(BurpBubbleOpacity, 1, 120, value => BurpBubbleOpacity = value, CubicOut),
            TweenAsync(BurpBubbleScale, 1, 220, value => BurpBubbleScale = value, SpringOut),
            TweenAsync(BurpBubbleTranslationX, 136, 220, value => BurpBubbleTranslationX = value, CubicOut),
            TweenAsync(BurpBubbleTranslationY, -166, 220, value => BurpBubbleTranslationY = value, CubicOut),
            TweenAsync(DrinkerRotation, 5, 160, value => DrinkerRotation = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(BurpBubbleTranslationX, 148, 420, value => BurpBubbleTranslationX = value, CubicOut),
            TweenAsync(BurpBubbleTranslationY, -194, 420, value => BurpBubbleTranslationY = value, CubicOut),
            TweenAsync(BurpBubbleOpacity, 0, 420, value => BurpBubbleOpacity = value, CubicIn),
            TweenAsync(BeerButtonScale, 1.04, 220, value => BeerButtonScale = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(BeerButtonScale, 1, 260, value => BeerButtonScale = value, BounceOut),
            TweenAsync(BeerImageOpacity, 1, 180, value => BeerImageOpacity = value, CubicOut),
            TweenAsync(BeerImageScale, 1, 180, value => BeerImageScale = value, CubicOut),
            TweenAsync(DrinkerOpacity, 0, 240, value => DrinkerOpacity = value, CubicIn),
            TweenAsync(DrinkerTranslationX, 112, 240, value => DrinkerTranslationX = value, CubicIn),
            TweenAsync(DrinkerTranslationY, -18, 240, value => DrinkerTranslationY = value, CubicIn));
    }

    private void ResetAnimationState()
    {
        BeerButtonScale = 1;
        BeerButtonOpacity = 1;
        BeerImageOpacity = 1;
        BeerImageScale = 1;
        FlyingBeerOpacity = 0;
        FlyingBeerScale = 1;
        FlyingBeerRotation = 0;
        FlyingBeerTranslationX = 0;
        FlyingBeerTranslationY = 0;
        DrinkerOpacity = 0;
        DrinkerScale = 0.66;
        DrinkerRotation = 0;
        DrinkerTranslationX = 112;
        DrinkerTranslationY = -18;
        BellyPulseOpacity = 0;
        BellyPulseScale = 0.5;
        BurpBubbleOpacity = 0;
        BurpBubbleScale = 0.35;
        BurpBubbleTranslationX = 120;
        BurpBubbleTranslationY = -142;
    }

    private static async Task TweenAsync(
        double from,
        double to,
        int durationMs,
        Action<double> update,
        Func<double, double> easing)
    {
        var steps = Math.Max(1, durationMs / 16);
        var delay = Math.Max(1, durationMs / steps);

        for (var step = 1; step <= steps; step++)
        {
            var progress = (double)step / steps;
            var eased = easing(progress);
            update(from + ((to - from) * eased));

            if (step < steps)
            {
                await Task.Delay(delay);
            }
        }

        update(to);
    }

    private static double CubicIn(double value)
    {
        return value * value * value;
    }

    private static double CubicOut(double value)
    {
        var remaining = 1 - value;
        return 1 - (remaining * remaining * remaining);
    }

    private static double CubicInOut(double value)
    {
        return value < 0.5
            ? 4 * value * value * value
            : 1 - Math.Pow(-2 * value + 2, 3) / 2;
    }

    private static double SpringOut(double value)
    {
        return value >= 1
            ? 1
            : 1 - (Math.Cos(value * Math.PI * 4.5) * Math.Exp(-value * 6));
    }

    private static double BounceOut(double value)
    {
        const double n1 = 7.5625;
        const double d1 = 2.75;

        if (value < 1 / d1)
        {
            return n1 * value * value;
        }

        if (value < 2 / d1)
        {
            value -= 1.5 / d1;
            return (n1 * value * value) + 0.75;
        }

        if (value < 2.5 / d1)
        {
            value -= 2.25 / d1;
            return (n1 * value * value) + 0.9375;
        }

        value -= 2.625 / d1;
        return (n1 * value * value) + 0.984375;
    }
}
