namespace BeerCounter.Api.Models;

public class BeerEntry
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public DateTime CreatedAt { get; set; }
    public User User { get; set; } = null!;
}