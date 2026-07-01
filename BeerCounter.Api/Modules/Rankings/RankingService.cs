using BeerCounter.Api.Data;
using BeerCounter.Lib.Rankings;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Api.Modules.Rankings;

public class RankingService
{
    private readonly AppDbContext _db;

    public RankingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IResult> GetRankingAsync()
    {
        var rankings = await _db.BeerEntries
            .GroupBy(x => x.Username)
            .Select(g => new RankingResponse
            {
                Username = g.Key,
                TotalBeers = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.TotalBeers)
            .ToListAsync();

        return Results.Ok(rankings);
    }
}