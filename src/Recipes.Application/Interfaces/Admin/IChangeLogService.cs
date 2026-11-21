using Recipes.Application.DTOs.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Application.Interfaces.Admin;

public interface IChangeLogService
{
    Task<IEnumerable<ChangeLogResponse>> GetByEntity(EntityType entityType, Guid entityUuid);
}
