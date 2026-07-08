using System.Collections.ObjectModel;
using System.Net;
using BeerCounter.App.Models;
using BeerCounter.App.Services;
using BeerCounter.App.Utilities;
using BeerCounter.Contracts.BeerEntries;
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
    [NotifyPropertyChangedFor(nameof(Last24HoursTotalText))]
    public partial int Last24HoursTotal { get; set; }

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

    [ObservableProperty]
    public partial double TotalCounterScale { get; set; }

    [ObservableProperty]
    public partial double PlusOneOpacity { get; set; }

    [ObservableProperty]
    public partial double PlusOneScale { get; set; }

    [ObservableProperty]
    public partial double PlusOneTranslationY { get; set; }

    [ObservableProperty]
    public partial bool IsAddBeerEnabled { get; set; }

    [ObservableProperty]
    public partial bool IsEntriesEmpty { get; set; }

    public string Last24HoursTotalText => Last24HoursTotal.ToString();

    public ObservableCollection<BeerEntryListItem> Entries { get; } = [];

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
        IsAddBeerEnabled = true;
        IsEntriesEmpty = true;
        ResetAnimationState();
    }

    [RelayCommand]
    private async Task AppearingAsync()
    {
        await LoadBeerEntriesAsync();
    }

    [RelayCommand]
    private async Task AddBeerAsync()
    {
        if (!IsAddBeerEnabled)
        {
            return;
        }

        IsAddBeerEnabled = false;
        BeerButtonOpacity = 0.74;
        ClearStatus();

        try
        {
            var result = await _apiClient.CreateBeerEntryAsync(1);

            if (!result.IsSuccess || result.Value is null)
            {
                await HandleFailureAsync(result.StatusCode, result.ErrorMessage);
                return;
            }

            await AnimateBeerAddedAsync(result.Value);
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel apontar a cerveja. {ex.Message}");
        }
        finally
        {
            BeerButtonOpacity = 1;
            ResetAnimationState();
            IsAddBeerEnabled = true;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadBeerEntriesAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(int id)
    {
        if (!IsAddBeerEnabled)
        {
            return;
        }

        var confirmed = await _dialogs.ConfirmAsync(
            "Remover registo",
            "Queres remover este registo?",
            "Remover",
            "Cancelar");

        if (!confirmed)
        {
            return;
        }

        IsAddBeerEnabled = false;
        IsRefreshing = true;
        ClearStatus();

        try
        {
            var result = await _apiClient.DeleteBeerEntryAsync(id);

            if (!result.IsSuccess)
            {
                await HandleFailureAsync(result.StatusCode, result.ErrorMessage);
                return;
            }

            await LoadBeerEntriesAsync(force: true);
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel remover o registo. {ex.Message}");
        }
        finally
        {
            IsRefreshing = false;
            IsAddBeerEnabled = true;
        }
    }

    private Task LoadBeerEntriesAsync()
    {
        return LoadBeerEntriesAsync(force: false);
    }

    private async Task LoadBeerEntriesAsync(bool force)
    {
        if (!force && !IsAddBeerEnabled)
        {
            IsRefreshing = false;
            return;
        }

        var ownsAddBeerEnabled = IsAddBeerEnabled;

        if (ownsAddBeerEnabled)
        {
            IsAddBeerEnabled = false;
        }

        IsRefreshing = true;
        ClearStatus();

        try
        {
            var result = await _apiClient.GetBeerEntriesAsync();

            if (!result.IsSuccess || result.Value is null)
            {
                await HandleFailureAsync(result.StatusCode, result.ErrorMessage);
                return;
            }

            BindBeerEntries(result.Value);
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel carregar os registos. {ex.Message}");
        }
        finally
        {
            IsRefreshing = false;

            if (ownsAddBeerEnabled)
            {
                IsAddBeerEnabled = true;
            }
        }
    }

    private void BindBeerEntries(IReadOnlyList<BeerEntryResponse> entries)
    {
        var since = DateTime.Now.AddHours(-24);
        var myEntries = entries
            .Where(entry => string.Equals(entry.Username, _session.Username, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Last24HoursTotal = myEntries
            .Where(entry => entry.CreatedAt.ToLocalTime() >= since)
            .Sum(entry => entry.Quantity);

        var recentEntries = myEntries
            .OrderByDescending(entry => entry.CreatedAt)
            .Take(5);

        Entries.Clear();

        foreach (var recentEntry in recentEntries)
        {
            Entries.Add(CreateListItem(recentEntry));
        }

        IsEntriesEmpty = Entries.Count == 0;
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

    private async Task AnimateBeerAddedAsync(BeerEntryResponse entry)
    {
        ResetAnimationState();
        BeerButtonOpacity = 1;

        await Task.WhenAll(
            TweenAsync(BeerButtonScale, 0.94, 120, value => BeerButtonScale = value, CubicOut),
            TweenAsync(BeerImageScale, 0.94, 120, value => BeerImageScale = value, CubicOut));

        await Task.WhenAll(
            TweenAsync(BeerButtonScale, 1.03, 140, value => BeerButtonScale = value, CubicOut),
            TweenAsync(BeerImageScale, 1.04, 140, value => BeerImageScale = value, CubicOut));

        FlyingBeerOpacity = 1;
        BeerImageOpacity = 0;
        BurpBubbleOpacity = 1;
        BurpBubbleScale = 0.9;

        await Task.WhenAll(
            TweenAsync(FlyingBeerTranslationY, 194, 520, value => FlyingBeerTranslationY = value, CubicInOut),
            TweenAsync(FlyingBeerScale, 0.42, 520, value => FlyingBeerScale = value, CubicInOut),
            TweenAsync(FlyingBeerRotation, 16, 520, value => FlyingBeerRotation = value, CubicInOut),
            TweenAsync(BeerButtonScale, 0.98, 520, value => BeerButtonScale = value, CubicInOut),
            TweenAsync(BurpBubbleScale, 1, 180, value => BurpBubbleScale = value, SpringOut));

        Last24HoursTotal += entry.Quantity;
        AddRecentEntry(entry);
        PlusOneOpacity = 1;
        PlusOneScale = 0.8;
        PlusOneTranslationY = 16;

        await Task.WhenAll(
            PulseCounterAsync(),
            AnimatePlusOneAsync());

        await Task.WhenAll(
            TweenAsync(FlyingBeerTranslationY, 0, 440, value => FlyingBeerTranslationY = value, CubicInOut),
            TweenAsync(FlyingBeerScale, 1, 440, value => FlyingBeerScale = value, CubicInOut),
            TweenAsync(FlyingBeerRotation, 0, 440, value => FlyingBeerRotation = value, CubicInOut),
            TweenAsync(BeerButtonScale, 1.04, 300, value => BeerButtonScale = value, CubicOut));

        FlyingBeerOpacity = 0;

        await Task.WhenAll(
            TweenAsync(BurpBubbleOpacity, 0, 160, value => BurpBubbleOpacity = value, CubicIn),
            TweenAsync(BurpBubbleScale, 0.9, 160, value => BurpBubbleScale = value, CubicIn),
            TweenAsync(BeerImageOpacity, 1, 160, value => BeerImageOpacity = value, CubicOut),
            TweenAsync(BeerButtonScale, 1, 180, value => BeerButtonScale = value, BounceOut),
            TweenAsync(BeerImageScale, 1, 180, value => BeerImageScale = value, CubicOut));
    }

    private async Task PulseCounterAsync()
    {
        await TweenAsync(TotalCounterScale, 1.16, 120, value => TotalCounterScale = value, CubicOut);
        await TweenAsync(TotalCounterScale, 1, 220, value => TotalCounterScale = value, BounceOut);
    }

    private async Task AnimatePlusOneAsync()
    {
        await Task.WhenAll(
            TweenAsync(PlusOneTranslationY, -30, 560, value => PlusOneTranslationY = value, CubicOut),
            TweenAsync(PlusOneScale, 1.24, 560, value => PlusOneScale = value, CubicOut),
            TweenAsync(PlusOneOpacity, 0, 560, value => PlusOneOpacity = value, CubicIn));
    }

    private void AddRecentEntry(BeerEntryResponse entry)
    {
        Entries.Insert(0, CreateListItem(entry));

        while (Entries.Count > 5)
        {
            Entries.RemoveAt(Entries.Count - 1);
        }

        IsEntriesEmpty = Entries.Count == 0;
    }

    private static BeerEntryListItem CreateListItem(BeerEntryResponse entry)
    {
        var local = entry.CreatedAt.ToLocalTime();

        return new BeerEntryListItem
        {
            Id = entry.Id,
            Quantity = entry.Quantity,
            QuantityText = BeerText.Format(entry.Quantity),
            CreatedAtText = $"{local:dd/MM/yyyy HH:mm}"
        };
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
        BellyPulseOpacity = 0;
        BellyPulseScale = 0.5;
        BurpBubbleOpacity = 0;
        BurpBubbleScale = 0.84;
        BurpBubbleTranslationX = 120;
        BurpBubbleTranslationY = -142;
        TotalCounterScale = 1;
        PlusOneOpacity = 0;
        PlusOneScale = 0.8;
        PlusOneTranslationY = 16;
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
