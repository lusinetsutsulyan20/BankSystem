using BankingSystem.Domain.Entities;

namespace BankingSystem.Domain.Interfaces
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        Task<int> GetByIdAsync(T entity);
        Task<int> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? whereClause = null,
            string? orderBy = null,
            object? parameters = null);
    }
}
