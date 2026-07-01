using BeerCounter.Api.Data;
using BeerCounter.Api.Models;
using BeerCounter.Api.Services;
using BeerCounter.Lib.Users;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Api.Modules.Auth;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwtTokenService;

    public AuthService(AppDbContext db, JwtTokenService jwtTokenService)
    {
        _db = db;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<IResult> RegisterAsync(CreateUserRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(username))
            return Results.BadRequest("Username is required.");

        if (username.Length > 10)
            return Results.BadRequest("Username must have at most 10 characters.");

        if (string.IsNullOrWhiteSpace(request.Password))
            return Results.BadRequest("Password is required.");

        if (request.Password.Length < 6)
            return Results.BadRequest("Password must have at least 6 characters.");

        var exists = await _db.Users.AnyAsync(x => x.Username == username);

        if (exists)
            return Results.Conflict("Username already exists.");

        var user = new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Results.Created($"/users/{user.Username}", new UserResponse
        {
            Username = user.Username,
            CreatedAt = user.CreatedAt
        });
    }

    public async Task<IResult> LoginAsync(LoginRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(username))
            return Results.BadRequest("Username is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            return Results.BadRequest("Password is required.");

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Username == username);

        if (user is null)
            return Results.Unauthorized();

        var passwordOk = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!passwordOk)
            return Results.Unauthorized();

        var token = _jwtTokenService.GenerateToken(user.Username);

        return Results.Ok(new LoginResponse
        {
            Username = user.Username,
            Token = token
        });
    }
}