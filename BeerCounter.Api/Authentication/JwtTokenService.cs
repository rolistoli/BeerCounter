using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BeerCounter.Application.Abstractions.Security;
using Microsoft.IdentityModel.Tokens;

namespace BeerCounter.Api.Authentication;

public sealed class JwtTokenService : ITokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(string username)
    {
        var jwtKey = GetRequiredConfigurationValue("Jwt:Key");
        var jwtIssuer = GetRequiredConfigurationValue("Jwt:Issuer");
        var jwtAudience = GetRequiredConfigurationValue("Jwt:Audience");

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, username),
            new(JwtRegisteredClaimNames.Sub, username)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GetRequiredConfigurationValue(string key)
    {
        return _configuration[key]
            ?? throw new InvalidOperationException($"{key} is missing.");
    }
}
