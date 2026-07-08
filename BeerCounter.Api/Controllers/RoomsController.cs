using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BeerCounter.Api.Extensions;
using BeerCounter.Application.BeerEntries;
using BeerCounter.Application.Rankings;
using BeerCounter.Application.Rooms;
using BeerCounter.Contracts.BeerEntries;
using BeerCounter.Contracts.Rooms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeerCounter.Api.Controllers;

[ApiController]
[Authorize]
[Route("rooms")]
public sealed class RoomsController : ControllerBase
{
    private readonly IBeerEntryService _beerEntryService;
    private readonly IRankingService _rankingService;
    private readonly IRoomService _roomService;

    public RoomsController(
        IRoomService roomService,
        IBeerEntryService beerEntryService,
        IRankingService rankingService)
    {
        _roomService = roomService;
        _beerEntryService = beerEntryService;
        _rankingService = rankingService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoomRequest request, CancellationToken cancellationToken)
    {
        var result = await _roomService.CreateAsync(request, GetAuthenticatedUsername(), cancellationToken);

        return result.ToActionResult(
            this,
            room => Created($"/rooms/{room.Id}", room));
    }

    [HttpPost("join")]
    public async Task<IActionResult> Join([FromBody] JoinRoomRequest request, CancellationToken cancellationToken)
    {
        var result = await _roomService.JoinAsync(request, GetAuthenticatedUsername(), cancellationToken);

        return result.ToActionResult(this, Ok);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _roomService.GetForUserAsync(GetAuthenticatedUsername(), cancellationToken);

        return result.ToActionResult(this, Ok);
    }

    [HttpPost("{roomId:int}/beer-entries")]
    public async Task<IActionResult> CreateBeerEntry(
        int roomId,
        [FromBody] CreateBeerEntryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _beerEntryService.CreateInRoomAsync(
            roomId,
            request,
            GetAuthenticatedUsername(),
            cancellationToken);

        return result.ToActionResult(
            this,
            entry => Created($"/beer-entries/{entry.Id}", entry));
    }

    [HttpGet("{roomId:int}/ranking")]
    public async Task<IActionResult> GetRanking(int roomId, CancellationToken cancellationToken)
    {
        var result = await _rankingService.GetRoomRankingAsync(
            roomId,
            GetAuthenticatedUsername(),
            cancellationToken);

        return result.ToActionResult(this, Ok);
    }

    private string? GetAuthenticatedUsername()
    {
        return User.Identity?.Name
            ?? User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    }
}
