using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Application.Common.Errors;
using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.Rankings;

namespace BeerCounter.Application.Rankings;

public sealed class RankingService : IRankingService
{
    private readonly IBeerEntryRepository _beerEntries;
    private readonly IRoomRepository _rooms;

    public RankingService(IBeerEntryRepository beerEntries, IRoomRepository rooms)
    {
        _beerEntries = beerEntries;
        _rooms = rooms;
    }

    public Task<IReadOnlyList<RankingResponse>> GetRankingAsync(CancellationToken cancellationToken)
    {
        return _beerEntries.GetRankingAsync(cancellationToken);
    }

    public async Task<Result<IReadOnlyList<RankingResponse>>> GetRoomRankingAsync(
        int roomId,
        string? username,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return Result<IReadOnlyList<RankingResponse>>.Failure(
                ApplicationErrors.Unauthorized("Auth.UserMissing", "Authenticated user is missing."));
        }

        var room = await _rooms.GetByIdAsync(roomId, cancellationToken);

        if (room is null)
        {
            return Result<IReadOnlyList<RankingResponse>>.Failure(
                ApplicationErrors.NotFound("Rooms.NotFound", "Room not found."));
        }

        if (!await _rooms.IsMemberAsync(roomId, username, cancellationToken))
        {
            return Result<IReadOnlyList<RankingResponse>>.Failure(
                ApplicationErrors.Unauthorized("Rooms.NotMember", "User is not a member of this room."));
        }

        var ranking = await _beerEntries.GetRoomRankingAsync(roomId, cancellationToken);

        return Result<IReadOnlyList<RankingResponse>>.Success(ranking);
    }
}
