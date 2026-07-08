using BeerCounter.Application.Common.Results;
using BeerCounter.Contracts.BeerEntries;

namespace BeerCounter.Application.BeerEntries;

public interface IBeerEntryService
{
    Task<IReadOnlyList<BeerEntryResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<BeerEntryResponse>> CreateAsync(CreateBeerEntryRequest request, string? username, CancellationToken cancellationToken);
    Task<Result<BeerEntryResponse>> CreateInRoomAsync(int roomId, CreateBeerEntryRequest request, string? username, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(int id, string? username, CancellationToken cancellationToken);
}
