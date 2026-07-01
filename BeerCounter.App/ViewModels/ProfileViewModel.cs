using System.Collections.ObjectModel;
using System.Net;
using BeerCounter.App.Models;
using BeerCounter.App.Services;
using BeerCounter.App.Utilities;
using BeerCounter.Contracts.BeerEntries;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeerCounter.App.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly BeerCounterApiClient _apiClient;
    private readonly AppSession _session;
    private readonly IAppNavigator _navigator;
    private readonly IDialogService _dialogs;

    [ObservableProperty]
    public partial string UsernameTitle { get; set; }

    [ObservableProperty]
    public partial string ApiUrl { get; set; }

    [ObservableProperty]
    public partial string TodayText { get; set; }

    [ObservableProperty]
    public partial string WeekText { get; set; }

    [ObservableProperty]
    public partial string MonthText { get; set; }

    [ObservableProperty]
    public partial string AllTimeText { get; set; }

    [ObservableProperty]
    public partial bool IsEntriesEmpty { get; set; }

    public ProfileViewModel(
        BeerCounterApiClient apiClient,
        AppSession session,
        IAppNavigator navigator,
        IDialogService dialogs)
    {
        _apiClient = apiClient;
        _session = session;
        _navigator = navigator;
        _dialogs = dialogs;
        UsernameTitle = "Perfil";
        ApiUrl = string.Empty;
        TodayText = BeerText.Format(0);
        WeekText = BeerText.Format(0);
        MonthText = BeerText.Format(0);
        AllTimeText = BeerText.Format(0);
        IsEntriesEmpty = true;
    }

    public ObservableCollection<DailyBreakdownItem> DailyBreakdownItems { get; } = [];

    public ObservableCollection<BeerEntryListItem> Entries { get; } = [];

    [RelayCommand]
    private async Task AppearingAsync()
    {
        await LoadAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadAsync();
    }

    [RelayCommand]
    private void Logout()
    {
        _session.SignOut();
        _navigator.ShowLoginPage();
    }

    [RelayCommand]
    private async Task DeleteAsync(int id)
    {
        if (IsBusy)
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

        IsBusy = true;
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

            await LoadAsync(force: true);
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel remover o registo. {ex.Message}");
        }
        finally
        {
            IsRefreshing = false;
            IsBusy = false;
        }
    }

    private Task LoadAsync()
    {
        return LoadAsync(force: false);
    }

    private async Task LoadAsync(bool force)
    {
        if (IsBusy && !force)
        {
            return;
        }

        var ownsBusy = !IsBusy;

        if (ownsBusy)
        {
            IsBusy = true;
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

            BindProfile(result.Value);
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel carregar o perfil. {ex.Message}");
        }
        finally
        {
            IsRefreshing = false;

            if (ownsBusy)
            {
                IsBusy = false;
            }
        }
    }

    private void BindProfile(IReadOnlyList<BeerEntryResponse> entries)
    {
        UsernameTitle = _session.Username ?? "Perfil";
        ApiUrl = _session.BaseUrl;

        var today = DateTime.Today;
        var startOfWeek = DateBuckets.StartOfWeek(today);
        var startOfMonth = DateBuckets.StartOfMonth(today);

        var myEntries = entries
            .Where(entry => string.Equals(entry.Username, _session.Username, StringComparison.OrdinalIgnoreCase))
            .Select(entry => new
            {
                Entry = entry,
                Date = entry.CreatedAt.ToLocalTime().Date
            })
            .ToList();

        var todayTotal = myEntries
            .Where(entry => entry.Date == today)
            .Sum(entry => entry.Entry.Quantity);
        var weekTotal = myEntries
            .Where(entry => entry.Date >= startOfWeek)
            .Sum(entry => entry.Entry.Quantity);
        var monthTotal = myEntries
            .Where(entry => entry.Date >= startOfMonth)
            .Sum(entry => entry.Entry.Quantity);
        var allTimeTotal = myEntries.Sum(entry => entry.Entry.Quantity);

        TodayText = BeerText.Format(todayTotal);
        WeekText = BeerText.Format(weekTotal);
        MonthText = BeerText.Format(monthTotal);
        AllTimeText = BeerText.Format(allTimeTotal);

        var daily = Enumerable.Range(0, 7)
            .Select(offset => today.AddDays(-offset))
            .Reverse()
            .Select(day => new
            {
                Day = day,
                Total = myEntries
                    .Where(entry => entry.Date == day)
                    .Sum(entry => entry.Entry.Quantity)
            })
            .ToList();

        var max = Math.Max(1, daily.Max(item => item.Total));
        var dailyItems = daily.Select(item => new DailyBreakdownItem
        {
            Day = item.Day.ToString("ddd dd/MM"),
            TotalText = BeerText.Format(item.Total),
            Progress = (double)item.Total / max
        });

        DailyBreakdownItems.Clear();

        foreach (var dailyItem in dailyItems)
        {
            DailyBreakdownItems.Add(dailyItem);
        }

        var recentEntries = myEntries
            .OrderByDescending(entry => entry.Entry.CreatedAt)
            .Take(25)
            .Select(entry =>
            {
                var local = entry.Entry.CreatedAt.ToLocalTime();

                return new BeerEntryListItem
                {
                    Id = entry.Entry.Id,
                    Quantity = entry.Entry.Quantity,
                    QuantityText = BeerText.Format(entry.Entry.Quantity),
                    CreatedAtText = $"{local:dd/MM/yyyy HH:mm}"
                };
            });

        Entries.Clear();

        foreach (var recentEntry in recentEntries)
        {
            Entries.Add(recentEntry);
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
}
