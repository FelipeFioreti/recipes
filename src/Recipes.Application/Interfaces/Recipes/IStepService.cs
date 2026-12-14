using Recipes.Application.DTOs.Recipes;
using Recipes.Domain.Common;

namespace Recipes.Application.Interfaces.Recipes;

public interface IStepService
{
    Task<PagedResult<StepResponse>> GetAll(int page, int size);
    Task<StepResponse?> GetById(int id);
    Task<StepResponse?> Create(CreateStepRequest request);
    Task<StepResponse?> Update(UpdateStepRequest request);
    Task<bool> Disable(int id);
}
