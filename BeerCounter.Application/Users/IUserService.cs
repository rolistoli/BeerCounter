using BeerCounter.Contracts.Users;

namespace BeerCounter.Application.Users;

public interface IUserService
{
    Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken);
}
