using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.Rooms;

namespace BeerCounter.Application.Rooms;

public interface IRoomService
{
    Task<Result<RoomResponse>> CreateAsync(CreateRoomRequest request, string? username, CancellationToken cancellationToken);
    Task<Result<RoomResponse>> JoinAsync(JoinRoomRequest request, string? username, CancellationToken cancellationToken);
    Task<Result<IReadOnlyList<RoomResponse>>> GetForUserAsync(string? username, CancellationToken cancellationToken);
}
