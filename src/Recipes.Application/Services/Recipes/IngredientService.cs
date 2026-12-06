using Recipes.Application.Constants;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Interfaces.Recipes;
using Recipes.Application.Mappings;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Services.Recipes;

public class IngredientService(
    IIngredientRepository ingredientRepository,
    IRecipeRepository recipeRepository,
    IUserContext userContext,
    ILogger<IngredientService> logger) : IIngredientService
{
    public async Task<PagedResult<IngredientResponse>> GetAll(string? name, int page, int size)
    {
        logger.LogDebug("GetAll()");

        page = Math.Max(page, 0);
        size = Math.Clamp(size, 1, Pagination.MaxPageSize);

        var result = userContext.IsAdmin()
            ? await ingredientRepository.GetAll(name, page, size)
            : await ingredientRepository.GetAllForUser(userContext.GetUserId(), name, page, size);

        return new PagedResult<IngredientResponse>(result.Items.Select(ingredient => ingredient.ToResponse()),
            result.Total);
    }

    public async Task<IngredientResponse?> GetById(int id)
    {
        logger.LogDebug("GetById()");

        var ingredient = userContext.IsAdmin()
            ? await ingredientRepository.GetById(id)
            : await ingredientRepository.GetByIdForUser(id, userContext.GetUserId());

        return ingredient?.ToResponse();
    }

    public async Task<IngredientResponse?> Create(CreateIngredientRequest request)
    {
        logger.LogDebug("Create()");

        if (!await recipeRepository.CanAccessRecipe(request.RecipeId, userContext.GetUserId()))
            return null;

        var ingredient = await ingredientRepository.Create(
            new Ingredient(request.Name, request.Quantity, request.RecipeId, request.UnitId));

        return ingredient?.ToResponse();
    }

    public async Task<IngredientResponse?> Update(UpdateIngredientRequest request)
    {
        logger.LogDebug("Update()");

        var existingIngredient = userContext.IsAdmin()
            ? await ingredientRepository.GetById(request.Id)
            : await ingredientRepository.GetByIdForUser(request.Id, userContext.GetUserId());

        if (existingIngredient == null)
            return null;

        existingIngredient.Update(request.Name, request.Quantity, request.UnitId);

        var updatedIngredient = await ingredientRepository.Update(existingIngredient);

        return updatedIngredient?.ToResponse();
    }

    public async Task<bool> Disable(int id)
    {
        logger.LogDebug("Disable()");

        var ingredient = userContext.IsAdmin()
            ? await ingredientRepository.GetById(id)
            : await ingredientRepository.GetByIdForUser(id, userContext.GetUserId());

        if (ingredient == null)
            return false;

        ingredient.Disable();
        await ingredientRepository.Update(ingredient);

        return true;
    }
}
