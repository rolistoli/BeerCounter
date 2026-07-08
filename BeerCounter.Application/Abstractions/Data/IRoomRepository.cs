using BeerCounter.Domain.Rooms;

namespace BeerCounter.Application.Abstractions.Data;

public interface IRoomRepository
{
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);
    Task<Room?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<RoomMember?> GetMemberAsync(int roomId, string username, CancellationToken cancellationToken);
    Task<bool> IsMemberAsync(int roomId, string username, CancellationToken cancellationToken);
    Task<IReadOnlyList<RoomMember>> ListMembershipsForUserAsync(string username, CancellationToken cancellationToken);
    Task AddAsync(Room room, CancellationToken cancellationToken);
    Task AddMemberAsync(RoomMember member, CancellationToken cancellationToken);
}
