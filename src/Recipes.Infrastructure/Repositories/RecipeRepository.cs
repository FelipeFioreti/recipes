using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class RecipeRepository(ApplicationDbContext context) : IRecipeRepository
{
    private readonly DbSet<Recipe> _dbSet = context.Recipes;

    public async Task<PagedResult<Recipe>> GetAll(string? name, int page, int size)
    {
        return await GetPage(_dbSet, name, page, size);
    }

    public async Task<PagedResult<Recipe>> GetAllForUser(int userId, string? name, int page, int size)
    {
        return await GetPage(_dbSet.Where(recipe => recipe.UserId == userId), name, page, size);
    }

    public async Task<Recipe?> GetByIdForUser(int id, int userId, bool tracked = false)
    {
        return await SelectRecipe(tracked)
            .FirstOrDefaultAsync(recipe => recipe.Id == id && recipe.UserId == userId);
    }

    public async Task<Recipe?> GetById(int id, bool tracked = false)
    {
        return await SelectRecipe(tracked)
            .FirstOrDefaultAsync(recipe => recipe.Id == id);
    }

    public async Task<Recipe?> Create(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        await _dbSet.AddAsync(recipe);
        await context.SaveChangesAsync();
        return await GetById(recipe.Id);
    }

    public async Task<Recipe?> Update(Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);

        await context.SaveChangesAsync();
        return await GetById(recipe.Id);
    }

    public async Task<bool> CanAccessRecipe(int recipeId, int userId)
    {
        return await _dbSet.AnyAsync(recipe => recipe.Id == recipeId && recipe.UserId == userId);
    }

    private static async Task<PagedResult<Recipe>> GetPage(IQueryable<Recipe> query, string? name, int page, int size)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim().ToLower();
            query = query.Where(recipe =>
                EF.Functions.Unaccent(recipe.Name.ToLower()).Contains(EF.Functions.Unaccent(term)));
        }

        var total = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .AsSplitQuery()
            .Include(recipe => recipe.Category)
            .Include(recipe => recipe.Ingredients)
            .ThenInclude(ingredient => ingredient.Unit)
            .Include(recipe => recipe.Steps)
            .OrderByDescending(recipe => recipe.UpdatedAt)
            .ThenByDescending(recipe => recipe.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<Recipe>(items, total);
    }

    private IQueryable<Recipe> SelectRecipe(bool tracked)
    {
        var query = _dbSet
            .AsSplitQuery()
            .Include(recipe => recipe.Category)
            .Include(recipe => recipe.Ingredients)
            .ThenInclude(ingredient => ingredient.Unit)
            .Include(recipe => recipe.Steps
                .OrderBy(s => s.Position));

        return tracked ? query : query.AsNoTracking();
    }
}
