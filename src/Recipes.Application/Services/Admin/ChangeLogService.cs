using Recipes.Application.DTOs.Admin;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Mappings;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Interfaces.Admin;

namespace Recipes.Application.Services.Admin;

public class ChangeLogService(IChangeLogRepository changeLogRepository, ILogger<ChangeLogService> logger)
    : IChangeLogService
{
    public async Task<IEnumerable<ChangeLogResponse>> GetByEntity(EntityType entityType, Guid entityUuid)
    {
        logger.LogDebug("GetByEntity()");

        var changeLogs = await changeLogRepository.GetByEntity(entityType, entityUuid);

        return changeLogs.Select(changeLog => changeLog.ToResponse());
    }
}
