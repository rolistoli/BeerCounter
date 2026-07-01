using BeerCounter.Contracts.Rankings;

namespace BeerCounter.Application.Rankings;

public interface IRankingService
{
    Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken);
}
