using Recipes.Application.DTOs.Recipes;
using Recipes.Domain.Common;

namespace Recipes.Application.Interfaces.Recipes;

public interface IRecipeService
{
    Task<PagedResult<RecipeResponse>> GetAll(string? name, int page, int size);
    Task<RecipeResponse?> GetById(int id);
    Task<RecipeResponse?> Create(CreateRecipeRequest request);
    Task<RecipeResponse?> Update(UpdateRecipeRequest request);
    Task<bool> Disable(int id);
}
