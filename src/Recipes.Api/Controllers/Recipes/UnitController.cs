using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Recipes;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Exceptions;

namespace Recipes.Api.Controllers.Recipes;

[ApiController]
[Route("api/[controller]")]
public class UnitController(IUnitService unitService) : ControllerBase
{
    [Authorize(Roles = nameof(Roles.USER))]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UnitResponse>> Get(int id)
    {
        var unit = await unitService.GetById(id);

        return unit == null
            ? throw new NotFoundException($"Unit with id '{id}' was not found.")
            : Ok(unit);
    }

    [Authorize(Roles = nameof(Roles.USER))]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UnitResponse>>> GetAll([FromQuery] string? name,
        [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        var result = await unitService.GetAll(name, page, size);

        Response.Headers["X-Total-Count"] = result.Total.ToString();

        return Ok(result.Items);
    }

    [Authorize(Roles = nameof(Roles.ADMIN))]
    [HttpPost]
    public async Task<ActionResult<UnitResponse>> Create([FromBody] CreateUnitRequest request)
    {
        var unit = await unitService.Create(request);

        return unit == null
            ? throw new BadRequestException("Failed to create unit.")
            : Ok(unit);
    }

    [Authorize(Roles = nameof(Roles.ADMIN))]
    [HttpPut("")]
    public async Task<ActionResult<UnitResponse>> Update([FromBody] UpdateUnitRequest request)
    {
        var unit = await unitService.Update(request);

        return unit == null
            ? throw new NotFoundException($"Unit with id '{request.Id}' was not found.")
            : Ok(unit);
    }

    [Authorize(Roles = nameof(Roles.ADMIN))]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Disable(int id)
    {
        var disabled = await unitService.Disable(id);

        return !disabled ? throw new NotFoundException($"Unit with id '{id}' was not found.") : NoContent();
    }
}
