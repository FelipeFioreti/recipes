using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Recipes.Domain.Entities.Base;

namespace Recipes.Domain.Entities.Recipes;

public class Step : BaseEntity
{
    [SetsRequiredMembers]
    public Step()
    {
        Description = string.Empty;
    }

    [SetsRequiredMembers]
    public Step(int recipeId, int position, string description)
    {
        RecipeId = recipeId;
        Position = position;
        Description = description;
    }

    [SetsRequiredMembers]
    public Step(int? id, int recipeId, int position, string description)
        : this(recipeId, position, description)
    {
        if (id.HasValue)
            Id = id.Value;
    }

    public int RecipeId { get; set; }
    [JsonIgnore] public Recipe Recipe { get; set; } = null!;

    public int Position { get; set; }

    public required string Description { get; set; }

    public void Update(string description, int position)
    {
        Description = description;
        Position = position;
    }
}
