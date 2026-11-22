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
        [FromQuery] Guid entityUuid)
    {
        return Ok(await changeLogService.GetByEntity(entityType, entityUuid));
    }
}
