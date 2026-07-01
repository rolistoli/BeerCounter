namespace BeerCounter.Contracts.Users;

public sealed class LoginResponse
{
    public string Username { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}
