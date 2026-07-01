namespace BeerCounter.Contracts.Users;

public sealed class UserResponse
{
    public string Username { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
