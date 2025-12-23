using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Interfaces
{
    public interface IHistoryService 
    {
        Task<int> AddAsync(HistoryEntity entity); 
        Task<IEnumerable<HistoryEntity>> GetByCustomerId(int customerId);

    }
}
