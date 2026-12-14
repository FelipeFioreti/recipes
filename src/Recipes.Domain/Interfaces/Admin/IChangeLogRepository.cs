using Recipes.Domain.Common;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Interfaces.Admin;

public interface IChangeLogRepository
{
    Task<PagedResult<ChangeLog>> GetByEntity(EntityType entityType, Guid entityUuid, int page, int size);
    Task<ChangeLog> Create(ChangeLog changeLog);
}
