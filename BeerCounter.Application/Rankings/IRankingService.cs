using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.Rankings;

namespace BeerCounter.Application.Rankings;

public interface IRankingService
{
    Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken);
    Task<Result<IReadOnlyList<RankingResponse>>> GetRoomRankingAsync(int roomId, string? username, CancellationToken cancellationToken);
}
