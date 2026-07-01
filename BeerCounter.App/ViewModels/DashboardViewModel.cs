using System.Collections.ObjectModel;
using System.Net;
using BeerCounter.App.Models;
using BeerCounter.App.Services;
using BeerCounter.App.Utilities;
using BeerCounter.Contracts.BeerEntries;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeerCounter.App.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly BeerCounterApiClient _apiClient;
    private readonly AppSession _session;
    private readonly IAppNavigator _navigator;
    private readonly IDialogService _dialogs;

    [ObservableProperty]
    public partial string WeekRange { get; set; }

    [ObservableProperty]
    public partial string WeekTotalText { get; set; }

    [ObservableProperty]
    public partial string ParticipantsText { get; set; }

    [ObservableProperty]
    public partial bool IsRankingEmpty { get; set; }

    public DashboardViewModel(
        BeerCounterApiClient apiClient,
        AppSession session,
        IAppNavigator navigator,
        IDialogService dialogs)
    {
        _apiClient = apiClient;
        _session = session;
        _navigator = navigator;
        _dialogs = dialogs;
        WeekRange = string.Empty;
        WeekTotalText = BeerText.Format(0);
        ParticipantsText = "0";
        IsRankingEmpty = true;
    }

    public ObservableCollection<WeeklyRankingItem> RankingItems { get; } = [];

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

    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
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

            BindDashboard(result.Value);
        }
        catch (Exception ex)
        {
            ShowError($"Nao foi possivel carregar o dashboard. {ex.Message}");
        }
        finally
        {
            IsRefreshing = false;
            IsBusy = false;
        }
    }

    private void BindDashboard(IReadOnlyList<BeerEntryResponse> entries)
    {
        var today = DateTime.Today;
        var startOfWeek = DateBuckets.StartOfWeek(today);
        var endOfWeek = startOfWeek.AddDays(7);
        var weeklyEntries = entries
            .Where(entry =>
            {
                var localDate = entry.CreatedAt.ToLocalTime().Date;
                return localDate >= startOfWeek && localDate < endOfWeek;
            })
            .ToList();

        var total = weeklyEntries.Sum(entry => entry.Quantity);
        var participants = weeklyEntries
            .Select(entry => entry.Username)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        WeekRange = $"{startOfWeek:dd MMM} - {endOfWeek.AddDays(-1):dd MMM}";
        WeekTotalText = BeerText.Format(total);
        ParticipantsText = participants.ToString();

        var top = weeklyEntries
            .GroupBy(entry => entry.Username)
            .Select(group => new
            {
                Username = group.Key,
                Total = group.Sum(entry => entry.Quantity)
            })
            .OrderByDescending(item => item.Total)
            .ThenBy(item => item.Username)
            .Take(10)
            .ToList();

        var max = Math.Max(1, top.FirstOrDefault()?.Total ?? 0);
        var rankingItems = top.Select((item, index) => new WeeklyRankingItem
        {
            Position = index + 1,
            Username = item.Username,
            TotalText = BeerText.Format(item.Total),
            Progress = (double)item.Total / max
        });

        RankingItems.Clear();

        foreach (var rankingItem in rankingItems)
        {
            RankingItems.Add(rankingItem);
        }

        IsRankingEmpty = RankingItems.Count == 0;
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
