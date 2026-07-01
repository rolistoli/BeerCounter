namespace BeerCounter.App.Models;

public sealed class BeerEntryListItem
{
    public int Id { get; init; }
    public int Quantity { get; init; }
    public string QuantityText { get; init; } = string.Empty;
    public string CreatedAtText { get; init; } = string.Empty;
}
