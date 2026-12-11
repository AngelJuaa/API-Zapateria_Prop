using System.Linq.Expressions;

namespace Zapateria.Repository;

public interface IRepository<TEntity> where TEntity : class
{
    Task<IEnumerable<TEntity>> Get();
    Task<TEntity?> GetById(int id);
    Task<bool> Any(Expression<Func<TEntity, bool>> predicate);
    Task Add(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task Save();
}
