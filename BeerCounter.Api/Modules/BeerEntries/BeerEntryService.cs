using System.Security.Claims;
using BeerCounter.Api.Data;
using BeerCounter.Api.Models;
using BeerCounter.Lib.BeerEntries;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Api.Modules.BeerEntries;

public class BeerEntryService
{
    private readonly AppDbContext _db;

    public BeerEntryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IResult> GetAllAsync()
    {
        var entries = await _db.BeerEntries
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new BeerEntryResponse
            {
                Id = x.Id,
                Username = x.Username,
                Quantity = x.Quantity,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Results.Ok(entries);
    }

    public async Task<IResult> CreateAsync(CreateBeerEntryRequest request, ClaimsPrincipal user)
    {
        var username = user.Identity?.Name;

        if (string.IsNullOrWhiteSpace(username))
            return Results.Unauthorized();

        if (request.Quantity <= 0)
            return Results.BadRequest("Quantity must be greater than 0.");

        var userExists = await _db.Users.AnyAsync(x => x.Username == username);

        if (!userExists)
            return Results.NotFound("User not found.");

        var entry = new BeerEntry
        {
            Username = username,
            Quantity = request.Quantity
        };

        _db.BeerEntries.Add(entry);
        await _db.SaveChangesAsync();

        return Results.Created($"/beer-entries/{entry.Id}", new BeerEntryResponse
        {
            Id = entry.Id,
            Username = entry.Username,
            Quantity = entry.Quantity,
            CreatedAt = entry.CreatedAt
        });
    }

    public async Task<IResult> DeleteAsync(int id, ClaimsPrincipal user)
    {
        var username = user.Identity?.Name;

        if (string.IsNullOrWhiteSpace(username))
            return Results.Unauthorized();

        var entry = await _db.BeerEntries.FirstOrDefaultAsync(x =>
            x.Id == id && x.Username == username);

        if (entry is null)
            return Results.NotFound();

        _db.BeerEntries.Remove(entry);
        await _db.SaveChangesAsync();

        return Results.NoContent();
    }
}