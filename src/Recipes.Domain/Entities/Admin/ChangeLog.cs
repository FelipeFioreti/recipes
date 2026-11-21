using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Nodes;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Admin;

[Table("ChangeLogs")]
public class ChangeLog : BaseEntity
{
    public ChangeLog()
    {
    }

    public ChangeLog(Guid entityUuid, EntityType entityType, JsonObject? oldValue, JsonObject? newValue)
    {
        EntityUuid = entityUuid;
        EntityType = entityType;
        OldValue = oldValue;
        NewValue = newValue;
    }

    public Guid EntityUuid { get; private set; }

    public EntityType EntityType { get; private set; }

    public JsonObject? OldValue { get; private set; }

    public JsonObject? NewValue { get; private set; }
}
