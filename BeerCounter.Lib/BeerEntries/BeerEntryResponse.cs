namespace BeerCounter.Lib.BeerEntries;

public class BeerEntryResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
}