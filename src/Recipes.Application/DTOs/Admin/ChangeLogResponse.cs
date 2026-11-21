using System.Text.Json.Nodes;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Application.DTOs.Admin;

public record ChangeLogResponse
{
    public ChangeLogResponse(ChangeLog changeLog)
    {
        Id = changeLog.Id;
        EntityType = changeLog.EntityType;
        EntityUuid = changeLog.EntityUuid;
        OldValue = changeLog.OldValue;
        NewValue = changeLog.NewValue;
        CreatedAt = changeLog.CreatedAt;
    }

    public int Id { get; init; }
    public EntityType EntityType { get; init; }
    public Guid EntityUuid { get; init; }
    public JsonObject? OldValue { get; init; }
    public JsonObject? NewValue { get; init; }
    public DateTime CreatedAt { get; init; }
}
