namespace BeerCounter.App.Models;

public sealed class WeeklyRankingItem
{
    public int Position { get; init; }
    public string Username { get; init; } = string.Empty;
    public string TotalText { get; init; } = string.Empty;
    public double Progress { get; init; }
}
