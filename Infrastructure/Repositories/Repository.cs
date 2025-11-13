using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

internal abstract class Repository<T>(ApplicationDbContext dbContext)
    where T : Entity
{
    protected readonly ApplicationDbContext DbContext = dbContext;

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await DbContext.Set<T>().AddAsync(entity, cancellationToken);
    }

    public async Task<T?> GetSingle(Guid sysId, CancellationToken cancellationToken = default)
    {
        return await DbContext
            .Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.SysId == sysId, cancellationToken);
    }

    public async Task<T?> GetSingleForUpdate(Guid sysId, CancellationToken cancellationToken = default)
    {
        return await DbContext
            .Set<T>()
            .FirstOrDefaultAsync(entity => entity.SysId == sysId, cancellationToken);
    }

    public async Task<T[]?> GetAll(CancellationToken cancellationToken = default)
    {
        return await DbContext
            .Set<T>()
            .ToArrayAsync(cancellationToken);
    }

    public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        var tracked = DbContext.ChangeTracker
            .Entries<T>()
            .FirstOrDefault(e => e.Entity.SysId == entity.SysId);

        if (tracked != null)
            DbContext.Entry(tracked.Entity).State = EntityState.Detached;

        DbContext.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }
}
