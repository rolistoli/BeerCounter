using BeerCounter.Api.Modules.Auth;
using BeerCounter.Api.Modules.BeerEntries;
using BeerCounter.Api.Modules.Rankings;
using BeerCounter.Api.Modules.Users;

namespace BeerCounter.Api.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapBeerCounterEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapUserEndpoints();
        app.MapAuthEndpoints();
        app.MapBeerEntryEndpoints();
        app.MapRankingEndpoints();

        return app;
    }
}