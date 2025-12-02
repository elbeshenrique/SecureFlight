using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SecureFlight.Core.DataTransferObjects;
using SecureFlight.Core.Interfaces;

namespace SecureFlight.Core.Services;

public class BaseService<TEntity>(IRepository<TEntity> repository) : IService<TEntity>
    where TEntity : class
{
    public async Task<OperationResult<IReadOnlyList<TEntity>>> GetAllAsync()
    {
        return OperationResult<IReadOnlyList<TEntity>>.Success(await repository.GetAllAsync());
    }

    public Task<OperationResult<IReadOnlyList<TEntity>>> GetByOrigin(FlightDataTransferObject origin)
    {
        throw new NotImplementedException();
    }

    public Task<OperationResult<IReadOnlyList<TEntity>>> GetByDestination(string destination)
    {
        throw new NotImplementedException();
    }

    public async Task<OperationResult<IReadOnlyList<TEntity>>> FilterAsync(Expression<Func<TEntity, bool>> predicate)
    {
        IReadOnlyList<TEntity> result = await repository.FilterAsync(predicate);
        return OperationResult<IReadOnlyList<TEntity>>.Success(result);
    }

    public async Task<OperationResult<TEntity>> FindAsync(params object[] keyValues)
    {
        var entity = await repository.GetByIdAsync(keyValues);
        return entity is null ?
            OperationResult<TEntity>.NotFound($"Entity with key values {string.Join(", ", keyValues)} was not found") :
            OperationResult<TEntity>.Success(entity);
    }
}