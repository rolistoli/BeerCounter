namespace BeerCounter.Contracts.Rankings;

public sealed class RankingResponse
{
    public string Username { get; init; } = string.Empty;
    public int TotalBeers { get; init; }
}
