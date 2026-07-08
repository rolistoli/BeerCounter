using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Domain.Rooms;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Infrastructure.Repositories;

public sealed class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _db;

    public RoomRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken)
    {
        return _db.Rooms.AnyAsync(room => room.Code == code, cancellationToken);
    }

    public Task<Room?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return _db.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(room => room.Code == code, cancellationToken);
    }

    public Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _db.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(room => room.Id == id, cancellationToken);
    }

    public Task<RoomMember?> GetMemberAsync(int roomId, string username, CancellationToken cancellationToken)
    {
        return _db.RoomMembers
            .AsNoTracking()
            .Include(member => member.Room)
            .FirstOrDefaultAsync(
                member => member.RoomId == roomId && member.Username == username,
                cancellationToken);
    }

    public Task<bool> IsMemberAsync(int roomId, string username, CancellationToken cancellationToken)
    {
        return _db.RoomMembers.AnyAsync(
            member => member.RoomId == roomId && member.Username == username,
            cancellationToken);
    }

    public async Task<IReadOnlyList<RoomMember>> ListMembershipsForUserAsync(
        string username,
        CancellationToken cancellationToken)
    {
        return await _db.RoomMembers
            .AsNoTracking()
            .Include(member => member.Room)
            .Where(member => member.Username == username)
            .OrderBy(member => member.Room.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Room room, CancellationToken cancellationToken)
    {
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddMemberAsync(RoomMember member, CancellationToken cancellationToken)
    {
        _db.RoomMembers.Add(member);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
