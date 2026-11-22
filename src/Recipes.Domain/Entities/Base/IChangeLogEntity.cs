using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Base;

public interface IChangeLogEntity
{
    static abstract EntityType Type { get; }
    Guid Uuid { get; }
    ICollection<ChangeLog> ChangeLogs { get; }
}
