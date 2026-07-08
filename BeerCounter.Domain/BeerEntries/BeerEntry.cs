using BeerCounter.Domain.Rooms;
using BeerCounter.Domain.Users;

namespace BeerCounter.Domain.BeerEntries;

public sealed class BeerEntry
{
    public BeerEntry(string username, int quantity, int? roomId = null)
    {
        Username = username;
        Quantity = quantity;
        RoomId = roomId;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public int? RoomId { get; private set; }
    public int Quantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public User User { get; private set; } = null!;
    public Room? Room { get; private set; }
}
