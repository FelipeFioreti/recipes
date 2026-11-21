using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Interfaces.Admin;

public interface IChangeLogRepository
{
    Task<IEnumerable<ChangeLog>> GetByEntity(EntityType entityType, Guid entityUuid);
    Task<ChangeLog> Create(ChangeLog changeLog);
}
