using Recipes.Domain.Common;
using Recipes.Domain.Entities.Admin;

namespace Recipes.Domain.Interfaces.Recipes;

public interface IUnitRepository
{
    Task<PagedResult<Unit>> GetAll(string? name, int page, int size);
    Task<Unit?> GetById(int id);
    Task<Unit?> Create(Unit unit);
    Task<Unit?> Update(Unit unit);
}
