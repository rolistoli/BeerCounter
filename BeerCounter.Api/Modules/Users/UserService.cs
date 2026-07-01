using BeerCounter.Api.Data;
using BeerCounter.Lib.Users;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Api.Modules.Users;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IResult> GetAllAsync()
    {
        var users = await _db.Users
            .OrderBy(x => x.Username)
            .Select(x => new UserResponse
            {
                Username = x.Username,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Results.Ok(users);
    }
}