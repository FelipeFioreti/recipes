using System.Text.Json.Nodes;
using Recipes.Application.Constants;
using Recipes.Application.DTOs.Admin;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Mappings;
using Recipes.Domain.Common;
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
    public async Task<PagedResult<ChangeLogResponse>> GetByEntity(EntityType entityType, Guid entityUuid, int page,
        int size)
    {
        logger.LogDebug("GetByEntity()");

        page = Math.Max(page, 0);
        size = Math.Clamp(size, 1, Pagination.MaxPageSize);

        var result = await changeLogRepository.GetByEntity(entityType, entityUuid, page, size);

        return new PagedResult<ChangeLogResponse>(result.Items.Select(changeLog => changeLog.ToResponse()),
            result.Total);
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
