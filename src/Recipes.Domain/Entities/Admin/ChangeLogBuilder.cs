using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Admin;

public static class ChangeLogBuilder
{
    private static readonly JsonSerializerOptions SnapshotOptions = new()
    {
        Converters = { new JsonStringEnumConverter() },
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { IgnoreNavigations }
        }
    };

    public static ChangeLog Build(
        EntityType entityType,
        Guid entityUuid,
        ChangeLogChanges change,
        string description,
        JsonObject? oldValue,
        JsonObject? newValue)
    {
        return new ChangeLog(entityUuid, entityType, change, description, oldValue, newValue);
    }

    public static JsonObject ToJsonObject(BaseEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return JsonSerializer.SerializeToNode(entity, entity.GetType(), SnapshotOptions)!.AsObject();
    }
    
    private static void IgnoreNavigations(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
            return;

        foreach (var property in typeInfo.Properties)
        {
            if (IsNavigation(property.PropertyType))
                property.ShouldSerialize = (_, _) => false;
        }
    }

    private static bool IsNavigation(Type type)
    {
        if (typeof(BaseEntity).IsAssignableFrom(type))
            return true;

        return type != typeof(string)
               && typeof(IEnumerable).IsAssignableFrom(type)
               && type.IsGenericType
               && typeof(BaseEntity).IsAssignableFrom(type.GetGenericArguments()[0]);
    }
}
