using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Common;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Interfaces.Admin;
using Recipes.Infrastructure.Data.Constants;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class ChangeLogRepository(ApplicationDbContext context) : IChangeLogRepository
{
    private readonly DbSet<ChangeLog> _dbSet = context.ChangeLogs;

    public async Task<PagedResult<ChangeLog>> GetByEntity(EntityType entityType, Guid entityUuid, int page, int size)
    {
        var query = _dbSet
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .Where(changeLog => changeLog.EntityType == entityType && changeLog.EntityUuid == entityUuid);

        var total = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .Include(changeLog => changeLog.User)
            .OrderByDescending(changeLog => changeLog.CreatedAt)
            .ThenByDescending(changeLog => changeLog.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<ChangeLog>(items, total);
    }

    public async Task<ChangeLog> Create(ChangeLog changeLog)
    {
        ArgumentNullException.ThrowIfNull(changeLog);

        await _dbSet.AddAsync(changeLog);
        await context.SaveChangesAsync();
        return changeLog;
    }
}
