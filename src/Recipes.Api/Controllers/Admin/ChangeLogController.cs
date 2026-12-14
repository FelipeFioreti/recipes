using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.Application.DTOs.Admin;
using Recipes.Application.Interfaces.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Api.Controllers.Admin;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(Roles.ADMIN))]
public class ChangeLogController(IChangeLogService changeLogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChangeLogResponse>>> GetByEntity(
        [FromQuery] EntityType entityType,
        [FromQuery] Guid entityUuid,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var result = await changeLogService.GetByEntity(entityType, entityUuid, page, size);

        Response.Headers["X-Total-Count"] = result.Total.ToString();

        return Ok(result.Items);
    }
}
