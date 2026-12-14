using Recipes.Application.DTOs.Recipes;
using Recipes.Domain.Common;

namespace Recipes.Application.Interfaces.Recipes;

public interface ICategoryService
{
    Task<PagedResult<CategoryResponse>> GetAll(string? name, int page, int size);
    Task<CategoryResponse?> GetById(int id);
    Task<CategoryResponse?> Create(CreateCategoryRequest request);
    Task<CategoryResponse?> Update(UpdateCategoryRequest request);
    Task<bool> Disable(int id);
}
