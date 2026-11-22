using System.Text.Json.Nodes;
using Recipes.Application.DTOs.Admin;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Application.Interfaces.Admin;

public interface IChangeLogService
{
    Task<IEnumerable<ChangeLogResponse>> GetByEntity(EntityType entityType, Guid entityUuid);

    Task RegisterChange<TEntity>(
        TEntity entity,
        ChangeLogChanges change,
        string description,
        JsonObject? oldValue,
        JsonObject? newValue) where TEntity : IChangeLogEntity;
}
