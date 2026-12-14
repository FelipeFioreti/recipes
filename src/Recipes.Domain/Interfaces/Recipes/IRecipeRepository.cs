using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;

namespace Recipes.Domain.Interfaces.Recipes;

public interface IRecipeRepository
{
    Task<PagedResult<Recipe>> GetAll(string? name, int page, int size);
    Task<PagedResult<Recipe>> GetAllForUser(int userId, string? name, int page, int size);
    Task<Recipe?> GetByIdForUser(int id, int userId, bool tracked = false);
    Task<Recipe?> GetById(int id, bool tracked = false);
    Task<Recipe?> Create(Recipe recipe);
    Task<Recipe?> Update(Recipe recipe);
    Task<bool> CanAccessRecipe(int recipeId, int userId);
}
