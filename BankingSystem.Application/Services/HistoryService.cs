using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;

namespace BankingSystem.Application.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly IHistoryRepository _historyRepository;
        public HistoryService(IHistoryRepository historyRepository)
        {
            _historyRepository=historyRepository;
        }

        public async Task<int> AddAsync(HistoryEntity entity)
        {
            entity.CreatedAt = DateTime.UtcNow;
            return await _historyRepository.AddAsync(entity);
        }

        public async Task<IEnumerable<HistoryEntity>> GetByCustomerId(int customerId)
        {
            return await _historyRepository.GetPagedAsync(
                pageNumber: 1,
                pageSize: 10,
                whereClause: "customer_id = @CustomerId",
                orderBy: "created_at DESC",
                parameters: new { CustomerId = customerId }
            );
        }

    }
}
