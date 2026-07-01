namespace BeerCounter.App.Models;

public sealed class DailyBreakdownItem
{
    public string Day { get; init; } = string.Empty;
    public string TotalText { get; init; } = string.Empty;
    public double Progress { get; init; }
}
