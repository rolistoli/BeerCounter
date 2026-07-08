namespace BeerCounter.Contracts.Rooms;

public sealed class RoomResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string? CreatedByUsername { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime JoinedAt { get; init; }
}
