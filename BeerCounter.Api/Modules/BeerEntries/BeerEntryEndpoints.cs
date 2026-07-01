using System.Security.Claims;
using BeerCounter.Lib.BeerEntries;

namespace BeerCounter.Api.Modules.BeerEntries;

public static class BeerEntryEndpoints
{
    public static IEndpointRouteBuilder MapBeerEntryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/beer-entries")
            .RequireAuthorization();

        group.MapGet("/", async (BeerEntryService beerEntryService) =>
        {
            return await beerEntryService.GetAllAsync();
        });

        group.MapPost("/", async (
            CreateBeerEntryRequest request,
            ClaimsPrincipal user,
            BeerEntryService beerEntryService) =>
        {
            return await beerEntryService.CreateAsync(request, user);
        });

        group.MapDelete("/{id:int}", async (
            int id,
            ClaimsPrincipal user,
            BeerEntryService beerEntryService) =>
        {
            return await beerEntryService.DeleteAsync(id, user);
        });

        return app;
    }
}