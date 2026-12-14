using System.Text.Json.Nodes;
using Recipes.Application.DTOs.Users;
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
        Change = changeLog.Change;
        Description = changeLog.Description;
        OldValue = changeLog.OldValue;
        NewValue = changeLog.NewValue;
        UserId = changeLog.UserId;
        User = changeLog.User is null
            ? null
            : new UserSummaryResponse(changeLog.User);
        CreatedAt = changeLog.CreatedAt;
    }

    public int Id { get; init; }
    public EntityType EntityType { get; init; }
    public Guid EntityUuid { get; init; }
    public ChangeLogChanges Change { get; init; }
    public string Description { get; init; } = string.Empty;
    public JsonObject? OldValue { get; init; }
    public JsonObject? NewValue { get; init; }
    public int? UserId { get; init; }
    public UserSummaryResponse? User { get; init; }
    public DateTime CreatedAt { get; init; }
}
