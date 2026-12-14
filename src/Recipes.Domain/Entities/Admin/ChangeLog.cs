using System.Text.Json.Nodes;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Users;

namespace Recipes.Domain.Entities.Admin;

public class ChangeLog : BaseEntity
{
    public ChangeLog()
    {
    }

    public ChangeLog(
        Guid entityUuid,
        EntityType entityType,
        ChangeLogChanges change,
        string description,
        JsonObject? oldValue,
        JsonObject? newValue,
        int? userId)
    {
        EntityUuid = entityUuid;
        EntityType = entityType;
        Change = change;
        Description = description;
        OldValue = oldValue;
        NewValue = newValue;
        UserId = userId;
    }

    public Guid EntityUuid { get; private set; }

    public EntityType EntityType { get; private set; }

    public ChangeLogChanges Change { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public JsonObject? OldValue { get; private set; }

    public JsonObject? NewValue { get; private set; }

    public int? UserId { get; private set; }

    public User? User { get; init; }
}
