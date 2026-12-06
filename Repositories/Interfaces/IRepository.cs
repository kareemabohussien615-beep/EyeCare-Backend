using EyeCare.Api.Models;
using System.Linq.Expressions;

namespace EyeCare.Api.Repositories.Interfaces;

/// <summary>
/// Small generic repository over an EF Core DbSet.
/// It deliberately does not hide the DbContext; complex queries can use
/// <see cref="Query"/> and then be executed with EF Core methods.
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(params object[] keyValues);

    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Remove(TEntity entity);

    /// <summary>
    /// Escape hatch for custom LINQ queries (for example Include/ThenInclude).
    /// </summary>
    IQueryable<TEntity> Query();
}
