using Recipes.Domain.Entities.Admin;

namespace Recipes.Application.DTOs.Recipes;

public record UnitResponse
{
    public UnitResponse(Unit unit)
    {
        Id = unit.Id;
        Uuid = unit.Uuid;
        Name = unit.Name;
        ShowAbbreviation = unit.ShowAbbreviation;
        Abbreviation = unit.Abbreviation;
        CreatedAt = unit.CreatedAt;
        UpdatedAt = unit.UpdatedAt;
        DeletedAt = unit.DeletedAt;
    }

    public int Id { get; init; }
    public Guid Uuid { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool ShowAbbreviation { get; init; }
    public string Abbreviation { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public DateTime? DeletedAt { get; init; }
}
