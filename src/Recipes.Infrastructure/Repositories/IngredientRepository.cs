using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class IngredientRepository(ApplicationDbContext context) : IIngredientRepository
{
    private readonly DbSet<Ingredient> _dbSet = context.Ingredients;

    public async Task<PagedResult<Ingredient>> GetAll(string? name, int page, int size)
    {
        return await GetPage(_dbSet, name, page, size);
    }

    public async Task<PagedResult<Ingredient>> GetAllForUser(int userId, string? name, int page, int size)
    {
        return await GetPage(_dbSet.Where(ingredient => ingredient.Recipe.UserId == userId), name, page, size);
    }

    public async Task<Ingredient?> GetById(int id)
    {
        return await _dbSet
            .Include(ingredient => ingredient.Unit)
            .FirstOrDefaultAsync(ingredient => ingredient.Id == id);
    }

    public async Task<Ingredient?> GetByIdForUser(int id, int userId)
    {
        return await _dbSet
            .Include(ingredient => ingredient.Unit)
            .FirstOrDefaultAsync(ingredient => ingredient.Id == id && ingredient.Recipe.UserId == userId);
    }

    public async Task<Ingredient?> Create(Ingredient ingredient)
    {
        await _dbSet.AddAsync(ingredient);
        await context.SaveChangesAsync();
        return ingredient;
    }

    public async Task<Ingredient?> Update(Ingredient ingredient)
    {
        _dbSet.Update(ingredient);
        await context.SaveChangesAsync();
        return ingredient;
    }

    private static async Task<PagedResult<Ingredient>> GetPage(IQueryable<Ingredient> query, string? name, int page,
        int size)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim().ToLower();
            query = query.Where(ingredient =>
                EF.Functions.Unaccent(ingredient.Name.ToLower()).Contains(EF.Functions.Unaccent(term)));
        }

        var total = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .Include(ingredient => ingredient.Unit)
            .OrderByDescending(ingredient => ingredient.UpdatedAt)
            .ThenByDescending(ingredient => ingredient.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<Ingredient>(items, total);
    }
}
