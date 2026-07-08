using BeerCounter.Domain.Users;

namespace BeerCounter.Domain.Rooms;

public sealed class RoomMember
{
    public RoomMember(string username, int roomId)
    {
        Username = username;
        RoomId = roomId;
        JoinedAt = DateTime.UtcNow;
    }

    public RoomMember(string username, Room room)
    {
        Username = username;
        Room = room;
        JoinedAt = DateTime.UtcNow;
    }

    public string Username { get; private set; } = string.Empty;
    public int RoomId { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public User User { get; private set; } = null!;
    public Room Room { get; private set; } = null!;
}
