using Recipes.Application.Constants;
using Recipes.Application.DTOs.Recipes;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Interfaces.Recipes;
using Recipes.Application.Mappings;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;

namespace Recipes.Application.Services.Recipes;

public class StepService(
    IStepRepository stepRepository,
    IRecipeRepository recipeRepository,
    IChangeLogService changeLogService,
    IUserContext userContext,
    ILogger<StepService> logger) : IStepService
{
    public async Task<PagedResult<StepResponse>> GetAll(int page, int size)
    {
        logger.LogDebug("GetAll()");

        page = Math.Max(page, 0);
        size = Math.Clamp(size, 1, Pagination.MaxPageSize);

        var result = userContext.IsAdmin()
            ? await stepRepository.GetAll(page, size)
            : await stepRepository.GetAllForUser(userContext.GetUserId(), page, size);

        return new PagedResult<StepResponse>(result.Items.Select(step => step.ToResponse()), result.Total);
    }

    public async Task<StepResponse?> GetById(int id)
    {
        logger.LogDebug("GetById()");

        var step = userContext.IsAdmin()
            ? await stepRepository.GetById(id)
            : await stepRepository.GetByIdForUser(id, userContext.GetUserId());

        return step?.ToResponse();
    }

    public async Task<StepResponse?> Create(CreateStepRequest request)
    {
        logger.LogDebug("Create()");

        var hasAccessToRecipe = await CanAccessRecipe(request.RecipeId);

        if (!hasAccessToRecipe)
            return null;

        var recipe = await recipeRepository.GetById(request.RecipeId);

        if (recipe == null)
            return null;

        var oldValue = ChangeLogBuilder.ToJsonObject(recipe);

        var step = await stepRepository.Create(new Step(request.RecipeId, request.Position, request.Description));

        if (step == null)
            return null;

        var updatedRecipe = await recipeRepository.GetById(request.RecipeId);

        if (updatedRecipe != null)
            await changeLogService.RegisterChange(updatedRecipe, ChangeLogChanges.UPDATE, "Step created",
                oldValue, ChangeLogBuilder.ToJsonObject(updatedRecipe));

        return step.ToResponse();
    }

    public async Task<StepResponse?> Update(UpdateStepRequest request)
    {
        logger.LogDebug("Update()");

        var existingStep = userContext.IsAdmin()
            ? await stepRepository.GetById(request.Id)
            : await stepRepository.GetByIdForUser(request.Id, userContext.GetUserId());

        if (existingStep == null)
            return null;

        var recipe = await recipeRepository.GetById(existingStep.RecipeId);

        if (recipe == null)
            return null;

        var oldValue = ChangeLogBuilder.ToJsonObject(recipe);

        existingStep.Update(request.Description, request.Position);

        var updatedStep = await stepRepository.Update(existingStep);

        if (updatedStep == null)
            return null;

        var updatedRecipe = await recipeRepository.GetById(existingStep.RecipeId);

        if (updatedRecipe != null)
            await changeLogService.RegisterChange(updatedRecipe, ChangeLogChanges.UPDATE, "Step updated",
                oldValue, ChangeLogBuilder.ToJsonObject(updatedRecipe));

        return updatedStep.ToResponse();
    }

    public async Task<bool> Disable(int id)
    {
        logger.LogDebug("Disable()");

        var step = userContext.IsAdmin()
            ? await stepRepository.GetById(id)
            : await stepRepository.GetByIdForUser(id, userContext.GetUserId());

        if (step == null)
            return false;

        var recipe = await recipeRepository.GetById(step.RecipeId);

        if (recipe == null)
            return false;

        var oldValue = ChangeLogBuilder.ToJsonObject(recipe);

        step.Disable();
        await stepRepository.Update(step);

        var updatedRecipe = await recipeRepository.GetById(step.RecipeId);

        if (updatedRecipe != null)
            await changeLogService.RegisterChange(updatedRecipe, ChangeLogChanges.UPDATE, "Step deleted",
                oldValue, ChangeLogBuilder.ToJsonObject(updatedRecipe));

        return true;
    }

    private async Task<bool> CanAccessRecipe(int recipeId)
    {
        if (userContext.IsAdmin())
            return await recipeRepository.GetById(recipeId) != null;

        return await recipeRepository.GetByIdForUser(recipeId, userContext.GetUserId()) != null;
    }
}
