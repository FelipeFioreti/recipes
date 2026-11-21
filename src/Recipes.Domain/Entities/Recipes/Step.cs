using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Base;
using Recipes.Domain.Entities.Enums;

namespace Recipes.Domain.Entities.Recipes;

[Table("Steps")]
public class Step : BaseEntity, IChangeLogEntity
{
    public const EntityType Type = EntityType.STEP;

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
    public Recipe Recipe { get; set; } = null!;

    public int Position { get; set; }

    [MaxLength(2000)] [Required] public required string Description { get; set; }

    [NotMapped] public ICollection<ChangeLog> ChangeLogs { get; } = [];

    public void Update(string description, int position)
    {
        Description = description;
        Position = position;
    }
}
