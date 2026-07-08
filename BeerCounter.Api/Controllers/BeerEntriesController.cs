using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BeerCounter.Api.Extensions;
using BeerCounter.Application.BeerEntries;
using BeerCounter.Contracts.BeerEntries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeerCounter.Api.Controllers;

[ApiController]
[Authorize]
[Route("beer-entries")]
public sealed class BeerEntriesController : ControllerBase
{
    private readonly IBeerEntryService _beerEntryService;

    public BeerEntriesController(IBeerEntryService beerEntryService)
    {
        _beerEntryService = beerEntryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var entries = await _beerEntryService.GetAllAsync(cancellationToken);

        return Ok(entries);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBeerEntryRequest request, CancellationToken cancellationToken)
    {
        var result = await _beerEntryService.CreateAsync(
            request,
            GetAuthenticatedUsername(),
            cancellationToken);

        return result.ToActionResult(
            this,
            entry => Created($"/beer-entries/{entry.Id}", entry));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _beerEntryService.DeleteAsync(
            id,
            GetAuthenticatedUsername(),
            cancellationToken);

        return result.ToActionResult(this, NoContent);
    }

    private string? GetAuthenticatedUsername()
    {
        return User.Identity?.Name
            ?? User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    }
}
