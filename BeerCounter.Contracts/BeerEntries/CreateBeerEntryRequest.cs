namespace BeerCounter.Contracts.BeerEntries;

public sealed class CreateBeerEntryRequest
{
    public int Quantity { get; init; } = 1;
}
