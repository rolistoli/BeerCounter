using BeerCounter.Contracts.Rankings;
using BeerCounter.Domain.BeerEntries;

namespace BeerCounter.Application.Abstractions.Data;

public interface IBeerEntryRepository
{
    Task<IReadOnlyList<BeerEntry>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<RankingResponse>> GetRoomRankingAsync(int roomId, CancellationToken cancellationToken);
    Task<BeerEntry?> GetByIdForUserAsync(int id, string username, CancellationToken cancellationToken);
    Task AddAsync(BeerEntry beerEntry, CancellationToken cancellationToken);
    Task RemoveAsync(BeerEntry beerEntry, CancellationToken cancellationToken);
}
