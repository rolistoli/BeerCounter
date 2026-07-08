using BeerCounter.Domain.Users;

namespace BeerCounter.Domain.Rooms;

public sealed class Room
{
    public Room(string name, string code, string createdByUsername)
    {
        Name = name;
        Code = code;
        CreatedByUsername = createdByUsername;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? CreatedByUsername { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public User? CreatedBy { get; private set; }
    public ICollection<RoomMember> Members { get; private set; } = [];

    public void AddMember(string username)
    {
        Members.Add(new RoomMember(username, this));
    }
}
