using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Contracts.Rankings;
using BeerCounter.Domain.BeerEntries;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Infrastructure.Persistence.Repositories;

public sealed class BeerEntryRepository : IBeerEntryRepository
{
    private readonly AppDbContext _db;

    public BeerEntryRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<BeerEntry>> ListAsync(CancellationToken cancellationToken)
    {
        return await _db.BeerEntries
            .AsNoTracking()
            .OrderByDescending(beerEntry => beerEntry.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken)
    {
        return await _db.BeerEntries
            .AsNoTracking()
            .GroupBy(beerEntry => beerEntry.Username)
            .Select(group => new RankingResponse
            {
                Username = group.Key,
                TotalBeers = group.Sum(beerEntry => beerEntry.Quantity)
            })
            .OrderByDescending(ranking => ranking.TotalBeers)
            .ToListAsync(cancellationToken);
    }

    public Task<BeerEntry?> GetByIdForUserAsync(
        int id,
        string username,
        CancellationToken cancellationToken)
    {
        return _db.BeerEntries.FirstOrDefaultAsync(
            beerEntry => beerEntry.Id == id && beerEntry.Username == username,
            cancellationToken);
    }

    public void Add(BeerEntry beerEntry)
    {
        _db.BeerEntries.Add(beerEntry);
    }

    public void Remove(BeerEntry beerEntry)
    {
        _db.BeerEntries.Remove(beerEntry);
    }
}
