namespace BeerCounter.Api.Modules.Rankings;

public static class RankingEndpoints
{
    public static IEndpointRouteBuilder MapRankingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/rankings");

        group.MapGet("/", async (RankingService rankingService) =>
        {
            return await rankingService.GetRankingAsync();
        });

        return app;
    }
}