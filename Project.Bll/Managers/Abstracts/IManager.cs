using Project.Bll.Dtos;
using Project.Entities.Models;

namespace Project.Bll.Managers.Abstracts
{
    public interface IManager<T, U> where T : class, IDto where U : BaseEntity
    {
        Task CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task<string> SoftDeleteAsync(int id);
        Task<string> HardDeleteAsync(int id);
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        List<T> GetActives();
        List<T> GetPassives();
        List<T> GetUpdateds();
    }
}





