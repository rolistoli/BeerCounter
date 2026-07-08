namespace BeerCounter.Contracts.BeerEntries;

public sealed class BeerEntryResponse
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public int? RoomId { get; init; }
    public int Quantity { get; init; }
    public DateTime CreatedAt { get; init; }
}
