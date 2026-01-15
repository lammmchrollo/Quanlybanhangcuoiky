using DAL.Interfaces;
using DAL.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _db;
        protected readonly DbSet<T> _set;

        public GenericRepository(AppDbContext db)
        {
            _db = db;
            _set = db.Set<T>();
        }

        public Task<T?> GetByIdAsync(int id) => _set.FindAsync(id).AsTask();

        public Task<List<T>> GetAllAsync() => _set.ToListAsync();

        public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => _set.Where(predicate).ToListAsync();

        public Task AddAsync(T entity) => _set.AddAsync(entity).AsTask();

        public void Update(T entity) => _set.Update(entity);

        public void Remove(T entity) => _set.Remove(entity);
    }
}
