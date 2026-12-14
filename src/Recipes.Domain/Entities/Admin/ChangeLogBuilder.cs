using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Admin;

public static class ChangeLogBuilder
{
    private static readonly JsonSerializerOptions SnapshotOptions = new()
    {
        Converters = { new JsonStringEnumConverter() },
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    public static ChangeLog Build(
        EntityType entityType,
        Guid entityUuid,
        ChangeLogChanges change,
        string description,
        JsonObject? oldValue,
        JsonObject? newValue,
        int? userId)
    {
        return new ChangeLog(entityUuid, entityType, change, description, oldValue, newValue, userId);
    }

    public static JsonObject ToJsonObject(BaseEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return JsonSerializer.SerializeToNode(entity, entity.GetType(), SnapshotOptions)!.AsObject();
    }
}
