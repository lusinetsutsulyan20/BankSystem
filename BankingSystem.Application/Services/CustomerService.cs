using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces; 

namespace BankingSystem.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IHistoryService _historyService;

        public CustomerService(ICustomerRepository customerRepository, IHistoryService historyService)
        {
            _customerRepository = customerRepository;
            _historyService = historyService;
        }

        public async Task<int> AddAsync(CustomerEntity entity)
        {
            if (entity == null) 
                throw new ArgumentNullException(nameof(entity));

            return await _customerRepository.GetByIdAsync(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _customerRepository.DeleteAsync(id);
        }

        public async Task<CustomerEntity?> GetById(int id)
        {
            return await _customerRepository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(CustomerEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return await (_customerRepository.UpdateAsync(entity));
        }


        public async Task<bool> Deposit(decimal amount, int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                return false;

            if (amount > 0)
            {
                customer.Balance += amount;
                await _customerRepository.UpdateAsync(customer);
            }
            await _historyService.AddAsync(new HistoryEntity
            {
                SenderId = customerId,
                Amount = amount,
                Type = "DEPOSIT"
            });

            return true;
        }
        public async Task<bool> Withdraw(decimal amount, int customerId)
        {

            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));

            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                throw new InvalidOperationException($"customer not found");

            if (customer.Balance < amount)
                throw new InvalidOperationException("");


            if (amount > 0 && customer.Balance > amount)
            {
                customer.Balance -= amount;
                await _customerRepository.UpdateAsync(customer);
            }

            await _historyService.AddAsync(new HistoryEntity
            {
                SenderId = customerId,
                Amount = amount,
                Type = "WITHDRAW"
            });

            return true;
        }

    }
}
