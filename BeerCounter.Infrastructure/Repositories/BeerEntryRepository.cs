using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Contracts.Rankings;
using BeerCounter.Domain.BeerEntries;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Infrastructure.Repositories;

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

    public async Task<IReadOnlyList<RankingResponse>> GetRoomRankingAsync(
        int roomId,
        CancellationToken cancellationToken)
    {
        return await _db.BeerEntries
            .AsNoTracking()
            .Where(beerEntry => beerEntry.RoomId == roomId)
            .Join(
                _db.RoomMembers.AsNoTracking().Where(member => member.RoomId == roomId),
                beerEntry => beerEntry.Username,
                member => member.Username,
                (beerEntry, member) => new { beerEntry, member })
            .Where(item => item.beerEntry.CreatedAt >= item.member.JoinedAt)
            .GroupBy(item => item.beerEntry.Username)
            .Select(group => new RankingResponse
            {
                Username = group.Key,
                TotalBeers = group.Sum(item => item.beerEntry.Quantity)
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

    public async Task AddAsync(BeerEntry beerEntry, CancellationToken cancellationToken)
    {
        _db.BeerEntries.Add(beerEntry);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(BeerEntry beerEntry, CancellationToken cancellationToken)
    {
        _db.BeerEntries.Remove(beerEntry);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
