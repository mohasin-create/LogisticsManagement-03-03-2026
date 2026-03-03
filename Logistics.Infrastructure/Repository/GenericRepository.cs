using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Repository;

public class GenericRepository<T> where T : class
{
    protected readonly DbContext _db;
    protected readonly DbSet<T> _set;

    public GenericRepository(DbContext db)
    {
        _db = db;
        _set = _db.Set<T>();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public virtual async Task<T?> GetAsync(Func<T, bool> predicate)
        => await Task.FromResult(_set.Local.FirstOrDefault(predicate) ?? _set.AsQueryable().FirstOrDefault(predicate));

    public virtual async Task<List<T>> GetAllAsync()
        => await _set.ToListAsync();

    public virtual async Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        await _db.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(T entity)
    {
        _set.Remove(entity);
        await _db.SaveChangesAsync();
    }
}