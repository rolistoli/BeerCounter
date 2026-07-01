using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Application.Common.Errors;
using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.BeerEntries;
using BeerCounter.Domain.BeerEntries;

namespace BeerCounter.Application.BeerEntries;

public sealed class BeerEntryService : IBeerEntryService
{
    private readonly IBeerEntryRepository _beerEntries;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _users;

    public BeerEntryService(
        IBeerEntryRepository beerEntries,
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _beerEntries = beerEntries;
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<BeerEntryResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entries = await _beerEntries.ListAsync(cancellationToken);

        return entries
            .Select(ToResponse)
            .ToList();
    }

    public async Task<Result<BeerEntryResponse>> CreateAsync(
        CreateBeerEntryRequest request,
        string? username,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return Result<BeerEntryResponse>.Failure(
                ApplicationErrors.Unauthorized("Auth.UserMissing", "Authenticated user is missing."));
        }

        if (request.Quantity <= 0)
        {
            return Result<BeerEntryResponse>.Failure(
                ApplicationErrors.Validation("BeerEntries.QuantityPositive", "Quantity must be greater than 0."));
        }

        if (!await _users.ExistsAsync(username, cancellationToken))
        {
            return Result<BeerEntryResponse>.Failure(
                ApplicationErrors.NotFound("Users.NotFound", "User not found."));
        }

        var entry = new BeerEntry(username, request.Quantity);

        _beerEntries.Add(entry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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

        _beerEntries.Remove(entry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static BeerEntryResponse ToResponse(BeerEntry entry)
    {
        return new BeerEntryResponse
        {
            Id = entry.Id,
            Username = entry.Username,
            Quantity = entry.Quantity,
            CreatedAt = entry.CreatedAt
        };
    }
}
