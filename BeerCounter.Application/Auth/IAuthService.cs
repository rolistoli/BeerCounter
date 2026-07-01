using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.Users;

namespace BeerCounter.Application.Auth;

public interface IAuthService
{
    Task<Result<UserResponse>> RegisterAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
