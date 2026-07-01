using BeerCounter.Domain.Users;

namespace BeerCounter.Domain.BeerEntries;

public sealed class BeerEntry
{
    private BeerEntry()
    {
    }

    public BeerEntry(string username, int quantity)
    {
        Username = username;
        Quantity = quantity;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public User User { get; private set; } = null!;
}
