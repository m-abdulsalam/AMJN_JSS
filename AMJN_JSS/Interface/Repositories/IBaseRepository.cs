using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AMJN_JSS.Interface.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
            Task<T?> GetByIdAsync(int id);
            Task<IEnumerable<T>> GetAllAsync();
            Task<IEnumerable<T>> GetWhereAsync(Expression<Func<T, bool>> result);
            Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
            Task AddAsync(T entity);
            void Update(T entity);
            void Delete(T entity);
            Task<bool> SaveChangesAsync();
        }
    }
