using Microsoft.EntityFrameworkCore;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Interfaces.Admin;
using Recipes.Infrastructure.Data.Constants;
using Recipes.Infrastructure.Data.Context;

namespace Recipes.Infrastructure.Repositories;

public class ChangeLogRepository(ApplicationDbContext context) : IChangeLogRepository
{
    private readonly DbSet<ChangeLog> _dbSet = context.ChangeLogs;

    public async Task<IEnumerable<ChangeLog>> GetByEntity(EntityType entityType, Guid entityUuid)
    {
        return await _dbSet
            .AsNoTracking()
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .Include(changeLog => changeLog.User)
            .Where(changeLog => changeLog.EntityType == entityType && changeLog.EntityUuid == entityUuid)
            .OrderByDescending(changeLog => changeLog.CreatedAt)
            .ThenByDescending(changeLog => changeLog.Id)
            .ToListAsync();
    }

    public async Task<ChangeLog> Create(ChangeLog changeLog)
    {
        ArgumentNullException.ThrowIfNull(changeLog);

        await _dbSet.AddAsync(changeLog);
        await context.SaveChangesAsync();
        return changeLog;
    }
}
