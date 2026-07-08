using BeerCounter.Application.Rankings;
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
    [HttpGet("global")]
    public async Task<IActionResult> GetRanking(CancellationToken cancellationToken)
    {
        var ranking = await _rankingService.GetRankingAsync(cancellationToken);

        return Ok(ranking);
    }
}
