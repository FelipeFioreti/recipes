using Recipes.Application.DTOs.Recipes;
using Recipes.Domain.Common;

namespace Recipes.Application.Interfaces.Recipes;

public interface IUnitService
{
    Task<PagedResult<UnitResponse>> GetAll(string? name, int page, int size);
    Task<UnitResponse?> GetById(int id);
    Task<UnitResponse?> Create(CreateUnitRequest request);
    Task<UnitResponse?> Update(UpdateUnitRequest request);
    Task<bool> Disable(int id);
}
