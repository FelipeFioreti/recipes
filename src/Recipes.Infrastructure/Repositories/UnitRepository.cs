using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Interfaces.Recipes;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class UnitRepository(ApplicationDbContext context) : IUnitRepository
{
    private readonly DbSet<Unit> _dbSet = context.Units;

    public async Task<PagedResult<Unit>> GetAll(string? name, int page, int size)
    {
        IQueryable<Unit> query = _dbSet;

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim().ToLower();
            query = query.Where(unit =>
                EF.Functions.Unaccent(unit.Name.ToLower()).Contains(EF.Functions.Unaccent(term)));
        }

        var total = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .OrderByDescending(unit => unit.UpdatedAt)
            .ThenByDescending(unit => unit.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<Unit>(items, total);
    }

    public async Task<Unit?> GetById(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<Unit?> Create(Unit unit)
    {
        await _dbSet.AddAsync(unit);
        await context.SaveChangesAsync();
        return unit;
    }

    public async Task<Unit?> Update(Unit unit)
    {
        _dbSet.Update(unit);
        await context.SaveChangesAsync();
        return unit;
    }
}
