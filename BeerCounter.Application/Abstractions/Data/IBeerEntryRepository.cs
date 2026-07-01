using BeerCounter.Contracts.Rankings;
using BeerCounter.Domain.BeerEntries;

namespace BeerCounter.Application.Abstractions.Data;

public interface IBeerEntryRepository
{
    Task<IReadOnlyList<BeerEntry>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken);
    Task<BeerEntry?> GetByIdForUserAsync(int id, string username, CancellationToken cancellationToken);
    void Add(BeerEntry beerEntry);
    void Remove(BeerEntry beerEntry);
}
