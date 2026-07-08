using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Application.Common.Errors;
using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.BeerEntries;
using BeerCounter.Domain.BeerEntries;

namespace BeerCounter.Application.BeerEntries;

public sealed class BeerEntryService : IBeerEntryService
{
    private readonly IBeerEntryRepository _beerEntries;
    private readonly IRoomRepository _rooms;
    private readonly IUserRepository _users;

    public BeerEntryService(
        IBeerEntryRepository beerEntries,
        IRoomRepository rooms,
        IUserRepository users)
    {
        _beerEntries = beerEntries;
        _rooms = rooms;
        _users = users;
    }

    public async Task<IReadOnlyList<BeerEntryResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entries = await _beerEntries.ListAsync(cancellationToken);

        return entries.Select(ToResponse).ToList();
    }

    public async Task<Result<BeerEntryResponse>> CreateAsync(CreateBeerEntryRequest request, string? username, CancellationToken cancellationToken)
    {
        var validation = await ValidateCreateAsync(request, username, cancellationToken);

        if (validation is not null)
        {
            return Result<BeerEntryResponse>.Failure(validation);
        }

        var entry = new BeerEntry(username!, request.Quantity);

        await _beerEntries.AddAsync(entry, cancellationToken);

        return Result<BeerEntryResponse>.Success(ToResponse(entry));
    }

    public async Task<Result<BeerEntryResponse>> CreateInRoomAsync(
        int roomId,
        CreateBeerEntryRequest request,
        string? username,
        CancellationToken cancellationToken)
    {
        var validation = await ValidateCreateAsync(request, username, cancellationToken);

        if (validation is not null)
        {
            return Result<BeerEntryResponse>.Failure(validation);
        }

        var room = await _rooms.GetByIdAsync(roomId, cancellationToken);

        if (room is null)
        {
            return Result<BeerEntryResponse>.Failure(
                ApplicationErrors.NotFound("Rooms.NotFound", "Room not found."));
        }

        if (!await _rooms.IsMemberAsync(roomId, username!, cancellationToken))
        {
            return Result<BeerEntryResponse>.Failure(
                ApplicationErrors.Unauthorized("Rooms.NotMember", "User is not a member of this room."));
        }

        var entry = new BeerEntry(username!, request.Quantity, roomId);

        await _beerEntries.AddAsync(entry, cancellationToken);

        return Result<BeerEntryResponse>.Success(ToResponse(entry));
    }

    public async Task<Result> DeleteAsync(
        int id,
        string? username,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return Result.Failure(
                ApplicationErrors.Unauthorized("Auth.UserMissing", "Authenticated user is missing."));
        }

        var entry = await _beerEntries.GetByIdForUserAsync(id, username, cancellationToken);

        if (entry is null)
        {
            return Result.Failure(
                ApplicationErrors.NotFound("BeerEntries.NotFound", "Beer entry not found."));
        }

        await _beerEntries.RemoveAsync(entry, cancellationToken);

        return Result.Success();
    }

    private static BeerEntryResponse ToResponse(BeerEntry entry)
    {
        return new BeerEntryResponse
        {
            Id = entry.Id,
            Username = entry.Username,
            RoomId = entry.RoomId,
            Quantity = entry.Quantity,
            CreatedAt = entry.CreatedAt
        };
    }

    private async Task<Error?> ValidateCreateAsync(
        CreateBeerEntryRequest request,
        string? username,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return ApplicationErrors.Unauthorized("Auth.UserMissing", "Authenticated user is missing.");
        }

        if (request.Quantity <= 0)
        {
            return ApplicationErrors.Validation("BeerEntries.QuantityPositive", "Quantity must be greater than 0.");
        }

        if (!await _users.ExistsAsync(username, cancellationToken))
        {
            return ApplicationErrors.NotFound("Users.NotFound", "User not found.");
        }

        return null;
    }
}
