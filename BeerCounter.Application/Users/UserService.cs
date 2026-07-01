using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Contracts.Users;

namespace BeerCounter.Application.Users;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await _users.ListAsync(cancellationToken);

        return users
            .Select(user => new UserResponse
            {
                Username = user.Username,
                CreatedAt = user.CreatedAt
            })
            .ToList();
    }
}
