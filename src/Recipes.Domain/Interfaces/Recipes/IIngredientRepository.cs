using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;

namespace Recipes.Domain.Interfaces.Recipes;

public interface IIngredientRepository
{
    Task<PagedResult<Ingredient>> GetAll(string? name, int page, int size);
    Task<PagedResult<Ingredient>> GetAllForUser(int userId, string? name, int page, int size);
    Task<Ingredient?> GetById(int id);
    Task<Ingredient?> GetByIdForUser(int id, int userId);
    Task<Ingredient?> Create(Ingredient ingredient);
    Task<Ingredient?> Update(Ingredient ingredient);
}
