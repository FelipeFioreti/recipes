using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
{
    private readonly DbSet<Category> _dbSet = context.Categories;

    public async Task<PagedResult<Category>> GetAll(string? name, int page, int size)
    {
        IQueryable<Category> query = _dbSet;

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim().ToLower();
            query = query.Where(category =>
                EF.Functions.Unaccent(category.Name.ToLower()).Contains(EF.Functions.Unaccent(term)));
        }

        var total = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .OrderByDescending(category => category.UpdatedAt)
            .ThenByDescending(category => category.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<Category>(items, total);
    }

    public async Task<Category?> GetById(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<Category?> Create(Category category)
    {
        await _dbSet.AddAsync(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<Category?> Update(Category category)
    {
        _dbSet.Update(category);
        await context.SaveChangesAsync();
        return category;
    }
}
