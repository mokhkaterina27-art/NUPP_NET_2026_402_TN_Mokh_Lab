using System.ComponentModel.DataAnnotations;
using GameOver.Common.Interfaces;
using GameOver.Infrastructure.Identity;
using GameOver.Infrastructure.Models;
using GameOver.REST.Extensions;
using GameOver.REST.Mapping;
using GameOver.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameOver.REST.Controllers;

[ApiController]
[Route("api/games")]
[Produces("application/json")]
public class GamesController : ControllerBase
{
    private readonly ICrudServiceAsync<VideoGameModel> _games;

    public GamesController(ICrudServiceAsync<VideoGameModel> games)
    {
        _games = games;
    }

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<GameResponse>>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10)
    {
        var games = await _games.ReadAllAsync(page, pageSize);

        return Ok(new PagedResponse<GameResponse>
        {
            Page = page,
            PageSize = pageSize,
            Items = games.Select(g => g.ToResponse()).ToList()
        });
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameResponse>> GetById(Guid id)
    {
        var game = await _games.FindAsync(id);
        if (game is null)
        {
            return NotFound();
        }

        return Ok(game.ToResponse());
    }

    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GameResponse>> Create(GameRequest request)
    {
        var game = request.ToModel(Guid.NewGuid());
        game.PriceHistory.Add(new PriceRecordModel { Price = game.Price, ChangedAt = DateTime.Now });

        if (!await _games.CreateAsync(game))
        {
            return Conflict();
        }

        var created = await _games.ReadAsync(game.PublicId);
        return CreatedAtAction(nameof(GetById), new { id = created.PublicId }, created.ToResponse());
    }

    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, GameRequest request)
    {
        var existing = await _games.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        var game = request.ToModel(id);
        if (game.Price != existing.Price)
        {
            game.PriceHistory.Add(new PriceRecordModel { Price = game.Price, ChangedAt = DateTime.Now });
        }

        await _games.UpdateAsync(game);
        return NoContent();
    }

    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [HttpPatch("{id:guid}/price")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameResponse>> ChangePrice(Guid id, GamePriceRequest request)
    {
        var game = await _games.FindAsync(id);
        if (game is null)
        {
            return NotFound();
        }

        if (game.Price != request.Price)
        {
            game.Price = request.Price;
            game.PriceHistory.Add(new PriceRecordModel { Price = request.Price, ChangedAt = DateTime.Now });
            await _games.UpdateAsync(game);
        }

        var updated = await _games.ReadAsync(id);
        return Ok(updated.ToResponse());
    }

    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var game = await _games.FindAsync(id);
        if (game is null)
        {
            return NotFound();
        }

        try
        {
            await _games.RemoveAsync(game);
        }
        catch (DbUpdateException)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Гру неможливо видалити",
                detail: "Гра входить до існуючих замовлень.");
        }

        return NoContent();
    }
}
