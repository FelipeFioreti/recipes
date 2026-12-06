using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Recipes;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Exceptions;

namespace Recipes.Api.Controllers.Recipes;

[ApiController]
[Authorize(Roles = nameof(Roles.USER))]
[Route("api/[controller]")]
public class IngredientController(IIngredientService ingredientService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<IngredientResponse>> GetById(int id)
    {
        var ingredient = await ingredientService.GetById(id);

        return ingredient == null
            ? throw new NotFoundException($"Ingredient with id '{id}' was not found.")
            : Ok(ingredient);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IngredientResponse>>> GetAll([FromQuery] string? name,
        [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        var result = await ingredientService.GetAll(name, page, size);

        Response.Headers["X-Total-Count"] = result.Total.ToString();

        return Ok(result.Items);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientResponse>> Create([FromBody] CreateIngredientRequest request)
    {
        var ingredient = await ingredientService.Create(request);

        return ingredient == null
            ? throw new BadRequestException("Failed to create ingredient.")
            : Ok(ingredient);
    }

    [HttpPut("")]
    public async Task<ActionResult<IngredientResponse>> Update([FromBody] UpdateIngredientRequest request)
    {
        var ingredient = await ingredientService.Update(request);

        return ingredient == null
            ? throw new NotFoundException($"Ingredient with id '{request.Id}' was not found.")
            : Ok(ingredient);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Disable(int id)
    {
        var disabled = await ingredientService.Disable(id);

        if (!disabled)
            throw new NotFoundException($"Ingredient with id '{id}' was not found.");

        return NoContent();
    }
}
