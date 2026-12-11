using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Zapateria.Models;

namespace Zapateria.Repository;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly StoreContext _context;

    public Repository(StoreContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TEntity>> Get() =>
        await _context.Set<TEntity>().AsNoTracking().ToListAsync();

    public async Task<TEntity?> GetById(int id) =>
        await _context.Set<TEntity>().FindAsync(id);

    public async Task<bool> Any(Expression<Func<TEntity, bool>> predicate) =>
        await _context.Set<TEntity>().AnyAsync(predicate);

    public async Task Add(TEntity entity) =>
        await _context.Set<TEntity>().AddAsync(entity);

    public void Update(TEntity entity) =>
        _context.Set<TEntity>().Update(entity);

    public void Delete(TEntity entity) =>
        _context.Set<TEntity>().Remove(entity);

    public async Task Save() =>
        await _context.SaveChangesAsync();
}
