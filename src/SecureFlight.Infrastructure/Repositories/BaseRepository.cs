using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SecureFlight.Core.Interfaces;

namespace SecureFlight.Infrastructure.Repositories;

public class BaseRepository<TEntity>(SecureFlightDbContext context)
    : IRepository<TEntity>
    where TEntity : class
{
    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<TEntity>> FilterAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await context.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        EntityEntry<TEntity> result = context.Update(entity);
        await SaveChangesAsync();
        return result.Entity;
    }

    public async Task<TEntity> GetByIdAsync(params object[] keyValues)
    {
        TEntity result = await context.Set<TEntity>().FindAsync(keyValues);
        return result;
    }

    public async Task<int> SaveChangesAsync() => await context.SaveChangesAsync();
}