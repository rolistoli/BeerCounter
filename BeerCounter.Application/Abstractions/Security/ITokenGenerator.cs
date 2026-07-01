namespace BeerCounter.Application.Abstractions.Security;

public interface ITokenGenerator
{
    string GenerateToken(string username);
}
