using Recipes.Domain.Entities.Recipes;

namespace Recipes.Application.DTOs.Recipes;

public record RecipeResponse
{
    public RecipeResponse(Recipe recipe)
    {
        Id = recipe.Id;
        Uuid = recipe.Uuid;
        Name = recipe.Name;
        Description = recipe.Description;
        CategoryId = recipe.CategoryId;
        UserId = recipe.UserId;

        Category = recipe.Category is null
            ? null
            : new CategoryResponse(recipe.Category);

        Ingredients = recipe.Ingredients
            .Select(ingredient => new IngredientResponse(ingredient))
            .ToList();
        Steps = recipe.Steps
            .OrderBy(step => step.Position)
            .Select(step => new StepResponse(step))
            .ToList();

        CreatedAt = recipe.CreatedAt;
        UpdatedAt = recipe.UpdatedAt;
        DeletedAt = recipe.DeletedAt;
    }

    public int Id { get; init; }
    public Guid Uuid { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int CategoryId { get; init; }
    public int UserId { get; init; }

    public CategoryResponse? Category { get; init; }
    public IReadOnlyCollection<IngredientResponse> Ingredients { get; init; } = [];
    public IReadOnlyCollection<StepResponse> Steps { get; init; } = [];

    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public DateTime? DeletedAt { get; init; }
}
