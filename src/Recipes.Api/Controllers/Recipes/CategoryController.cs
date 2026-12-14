using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Recipes;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Exceptions;

namespace Recipes.Api.Controllers.Recipes;

[ApiController]
[Route("api/[controller]")]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [Authorize(Roles = nameof(Roles.USER))]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryResponse>> Get(int id)
    {
        var category = await categoryService.GetById(id);

        return category == null
            ? throw new NotFoundException($"Category with id '{id}' was not found.")
            : Ok(category);
    }

    [Authorize(Roles = nameof(Roles.USER))]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAll([FromQuery] string? name,
        [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        var result = await categoryService.GetAll(name, page, size);

        Response.Headers["X-Total-Count"] = result.Total.ToString();

        return Ok(result.Items);
    }

    [Authorize(Roles = nameof(Roles.ADMIN))]
    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create([FromBody] CreateCategoryRequest request)
    {
        var category = await categoryService.Create(request);

        return category == null
            ? throw new BadRequestException("Failed to create category.")
            : Ok(category);
    }

    [Authorize(Roles = nameof(Roles.ADMIN))]
    [HttpPut("")]
    public async Task<ActionResult<CategoryResponse>> Update([FromBody] UpdateCategoryRequest request)
    {
        var category = await categoryService.Update(request);

        return category == null
            ? throw new NotFoundException($"Category with id '{request.Id}' was not found.")
            : Ok(category);
    }

    [Authorize(Roles = nameof(Roles.ADMIN))]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Disable(int id)
    {
        var disabled = await categoryService.Disable(id);

        return !disabled ? throw new NotFoundException($"Category with id '{id}' was not found.") : NoContent();
    }
}
