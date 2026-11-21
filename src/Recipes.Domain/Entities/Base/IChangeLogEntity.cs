using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Base;

public interface IChangeLogEntity
{
    Guid Uuid { get; }
    ICollection<ChangeLog> ChangeLogs { get; }
}
