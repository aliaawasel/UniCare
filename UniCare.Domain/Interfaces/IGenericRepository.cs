using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int? id);
        Task<T> GetByIdWithIncludeAsync(int id, params Expression<Func<T, object>>[] includes);

        Task<bool> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<T> SearchAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[]? includes);
        Task<bool> DeleteRangeAsync(IEnumerable<T> entities);
        Task<bool> AddRangeAsync(IEnumerable<T> entities);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdWithIncludeAsync(int id, Func<IQueryable<T>, IQueryable<T>> include);



    }

}
