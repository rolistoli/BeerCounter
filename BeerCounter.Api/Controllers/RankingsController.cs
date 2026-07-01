using BeerCounter.Application.Rankings;
using BeerCounter.Contracts.Rankings;
using Microsoft.AspNetCore.Mvc;

namespace BeerCounter.Api.Controllers;

[ApiController]
[Route("rankings")]
public sealed class RankingsController : ControllerBase
{
    private readonly IRankingService _rankingService;

    public RankingsController(IRankingService rankingService)
    {
        _rankingService = rankingService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RankingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRanking(CancellationToken cancellationToken)
    {
        var ranking = await _rankingService.GetRankingAsync(cancellationToken);

        return Ok(ranking);
    }
}
