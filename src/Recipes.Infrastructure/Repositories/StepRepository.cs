using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Recipes;
using Recipes.Domain.Interfaces.Recipes;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class StepRepository(ApplicationDbContext context) : IStepRepository
{
    private readonly DbSet<Step> _dbSet = context.Steps;

    public async Task<PagedResult<Step>> GetAll(int page, int size)
    {
        return await GetPage(_dbSet, page, size);
    }

    public async Task<PagedResult<Step>> GetAllForUser(int userId, int page, int size)
    {
        return await GetPage(_dbSet.Where(step => step.Recipe.UserId == userId), page, size);
    }

    public async Task<Step?> GetById(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(step => step.Id == id);
    }

    public async Task<Step?> GetByIdForUser(int id, int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(step => step.Id == id && step.Recipe.UserId == userId);
    }

    public async Task<Step?> Create(Step step)
    {
        await _dbSet.AddAsync(step);
        await context.SaveChangesAsync();
        return step;
    }

    public async Task<Step?> Update(Step step)
    {
        _dbSet.Update(step);
        await context.SaveChangesAsync();
        return step;
    }

    private static async Task<PagedResult<Step>> GetPage(IQueryable<Step> query, int page, int size)
    {
        var total = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .OrderByDescending(step => step.UpdatedAt)
            .ThenByDescending(step => step.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<Step>(items, total);
    }
}
