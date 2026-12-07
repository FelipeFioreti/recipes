using System.Text.Json.Nodes;
using Recipes.Application.DTOs.Admin;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Mappings;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Interfaces.Admin;

namespace Recipes.Application.Services.Admin;

public class ChangeLogService(
    IChangeLogRepository changeLogRepository,
    IUserContext userContext,
    ILogger<ChangeLogService> logger) : IChangeLogService
{
    public async Task<IEnumerable<ChangeLogResponse>> GetByEntity(EntityType entityType, Guid entityUuid)
    {
        logger.LogDebug("GetByEntity()");

        var changeLogs = await changeLogRepository.GetByEntity(entityType, entityUuid);

        return changeLogs.Select(changeLog => changeLog.ToResponse());
    }

    public async Task RegisterChange<TEntity>(
        TEntity entity,
        ChangeLogChanges change,
        string description,
        JsonObject? oldValue,
        JsonObject? newValue) where TEntity : IChangeLogEntity
    {
        logger.LogDebug("RegisterChange()");

        ArgumentNullException.ThrowIfNull(entity);

        var changeLog = ChangeLogBuilder.Build(TEntity.Type, entity.Uuid, change, description, oldValue, newValue,
            userContext.GetUserIdOrNull());

        await changeLogRepository.Create(changeLog);
    }
}
