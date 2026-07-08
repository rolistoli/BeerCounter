using System.Security.Cryptography;
using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Application.Common.Errors;
using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.Rooms;
using BeerCounter.Domain.Rooms;

namespace BeerCounter.Application.Rooms;

public sealed class RoomService : IRoomService
{
    private const int CodeLength = 6;
    private const int MaxCodeAttempts = 20;
    private const int MaxNameLength = 100;
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private readonly IRoomRepository _rooms;
    private readonly IUserRepository _users;

    public RoomService(IRoomRepository rooms, IUserRepository users)
    {
        _rooms = rooms;
        _users = users;
    }

    public async Task<Result<RoomResponse>> CreateAsync(
        CreateRoomRequest request,
        string? username,
        CancellationToken cancellationToken)
    {
        var userValidation = await ValidateUserAsync(username, cancellationToken);

        if (userValidation is not null)
        {
            return Result<RoomResponse>.Failure(userValidation);
        }

        var name = request.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<RoomResponse>.Failure(
                ApplicationErrors.Validation("Rooms.NameRequired", "Room name is required."));
        }

        if (name.Length > MaxNameLength)
        {
            return Result<RoomResponse>.Failure(
                ApplicationErrors.Validation("Rooms.NameTooLong", "Room name must have at most 100 characters."));
        }

        var code = await GenerateUniqueCodeAsync(cancellationToken);

        if (code is null)
        {
            return Result<RoomResponse>.Failure(
                ApplicationErrors.Conflict("Rooms.CodeGenerationFailed", "Could not generate a unique room code."));
        }

        var room = new Room(name, code, username!);
        room.AddMember(username!);

        await _rooms.AddAsync(room, cancellationToken);

        var member = room.Members.First();

        return Result<RoomResponse>.Success(ToResponse(room, member.JoinedAt));
    }

    public async Task<Result<RoomResponse>> JoinAsync(
        JoinRoomRequest request,
        string? username,
        CancellationToken cancellationToken)
    {
        var userValidation = await ValidateUserAsync(username, cancellationToken);

        if (userValidation is not null)
        {
            return Result<RoomResponse>.Failure(userValidation);
        }

        var code = NormalizeCode(request.Code);

        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<RoomResponse>.Failure(
                ApplicationErrors.Validation("Rooms.CodeRequired", "Room code is required."));
        }

        var room = await _rooms.GetByCodeAsync(code, cancellationToken);

        if (room is null)
        {
            return Result<RoomResponse>.Failure(
                ApplicationErrors.NotFound("Rooms.NotFound", "Room not found."));
        }

        var existingMember = await _rooms.GetMemberAsync(room.Id, username!, cancellationToken);

        if (existingMember is not null)
        {
            return Result<RoomResponse>.Success(ToResponse(existingMember));
        }

        var member = new RoomMember(username!, room.Id);

        await _rooms.AddMemberAsync(member, cancellationToken);

        return Result<RoomResponse>.Success(ToResponse(room, member.JoinedAt));
    }

    public async Task<Result<IReadOnlyList<RoomResponse>>> GetForUserAsync(
        string? username,
        CancellationToken cancellationToken)
    {
        var userValidation = await ValidateUserAsync(username, cancellationToken);

        if (userValidation is not null)
        {
            return Result<IReadOnlyList<RoomResponse>>.Failure(userValidation);
        }

        var memberships = await _rooms.ListMembershipsForUserAsync(username!, cancellationToken);
        var rooms = memberships.Select(ToResponse).ToList();

        return Result<IReadOnlyList<RoomResponse>>.Success(rooms);
    }

    private async Task<Error?> ValidateUserAsync(string? username, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return ApplicationErrors.Unauthorized("Auth.UserMissing", "Authenticated user is missing.");
        }

        if (!await _users.ExistsAsync(username, cancellationToken))
        {
            return ApplicationErrors.NotFound("Users.NotFound", "User not found.");
        }

        return null;
    }

    private async Task<string?> GenerateUniqueCodeAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaxCodeAttempts; attempt++)
        {
            var code = GenerateCode();

            if (!await _rooms.CodeExistsAsync(code, cancellationToken))
            {
                return code;
            }
        }

        return null;
    }

    private static string GenerateCode()
    {
        return new string(
            Enumerable.Range(0, CodeLength)
                .Select(_ => CodeAlphabet[RandomNumberGenerator.GetInt32(CodeAlphabet.Length)])
                .ToArray());
    }

    private static string NormalizeCode(string? code)
    {
        return code?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    private static RoomResponse ToResponse(RoomMember member)
    {
        return ToResponse(member.Room, member.JoinedAt);
    }

    private static RoomResponse ToResponse(Room room, DateTime joinedAt)
    {
        return new RoomResponse
        {
            Id = room.Id,
            Name = room.Name,
            Code = room.Code,
            CreatedByUsername = room.CreatedByUsername,
            CreatedAt = room.CreatedAt,
            JoinedAt = joinedAt
        };
    }
}
