using Project.Entities.Models;
using System.Linq.Expressions;

namespace Project.Dal.Repositories.Abstracts
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task CreateAsync(T entity);
        Task UpdateAsync(T originalEntity, T newEntity);
        Task DeleteAsync(T entity);
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        IQueryable<T> Where(Expression<Func<T, bool>> predicate);
        Task SaveChangesAsync();
    }
}





