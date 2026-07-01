using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Application.Abstractions.Security;
using BeerCounter.Application.Common.Errors;
using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.Users;
using BeerCounter.Domain.Users;

namespace BeerCounter.Application.Auth;

public sealed class AuthService : IAuthService
{
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _users;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<UserResponse>> RegisterAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var username = NormalizeUsername(request.Username);

        if (string.IsNullOrWhiteSpace(username))
        {
            return Result<UserResponse>.Failure(
                ApplicationErrors.Validation("Users.UsernameRequired", "Username is required."));
        }

        if (username.Length > 10)
        {
            return Result<UserResponse>.Failure(
                ApplicationErrors.Validation("Users.UsernameTooLong", "Username must have at most 10 characters."));
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return Result<UserResponse>.Failure(
                ApplicationErrors.Validation("Users.PasswordRequired", "Password is required."));
        }

        if (request.Password.Length < 6)
        {
            return Result<UserResponse>.Failure(
                ApplicationErrors.Validation("Users.PasswordTooShort", "Password must have at least 6 characters."));
        }

        if (await _users.ExistsAsync(username, cancellationToken))
        {
            return Result<UserResponse>.Failure(
                ApplicationErrors.Conflict("Users.UsernameAlreadyExists", "Username already exists."));
        }

        var user = new User(username, _passwordHasher.Hash(request.Password));

        _users.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserResponse>.Success(new UserResponse
        {
            Username = user.Username,
            CreatedAt = user.CreatedAt
        });
    }

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var username = NormalizeUsername(request.Username);

        if (string.IsNullOrWhiteSpace(username))
        {
            return Result<LoginResponse>.Failure(
                ApplicationErrors.Validation("Users.UsernameRequired", "Username is required."));
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return Result<LoginResponse>.Failure(
                ApplicationErrors.Validation("Users.PasswordRequired", "Password is required."));
        }

        var user = await _users.GetByUsernameAsync(username, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<LoginResponse>.Failure(
                ApplicationErrors.Unauthorized("Auth.InvalidCredentials", "Invalid credentials."));
        }

        return Result<LoginResponse>.Success(new LoginResponse
        {
            Username = user.Username,
            Token = _tokenGenerator.GenerateToken(user.Username)
        });
    }

    private static string NormalizeUsername(string? username)
    {
        return username?.Trim().ToLowerInvariant() ?? string.Empty;
    }
}
