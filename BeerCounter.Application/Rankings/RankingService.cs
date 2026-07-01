using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Contracts.Rankings;

namespace BeerCounter.Application.Rankings;

public sealed class RankingService : IRankingService
{
    private readonly IBeerEntryRepository _beerEntries;

    public RankingService(IBeerEntryRepository beerEntries)
    {
        _beerEntries = beerEntries;
    }

    public Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken)
    {
        return _beerEntries.GetRankingAsync(cancellationToken);
    }
}
