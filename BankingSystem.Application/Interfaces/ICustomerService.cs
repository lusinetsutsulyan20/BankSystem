using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<int> AddAsync(CustomerEntity entity);
        Task<bool> UpdateAsync(CustomerEntity entity);
        Task<bool> DeleteAsync(int id);
        Task<CustomerEntity?> GetById(int id);


        Task<bool> Deposit(decimal amount, int customerId); // +
        Task<bool> Withdraw(decimal amount, int customerId); // -
    }
}
