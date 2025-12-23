using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using System.Data;

namespace BankingSystem.Infrastructure.Repositories
{
    public class CustomerRepository : BaseRepository<CustomerEntity>,  ICustomerRepository
    {

        public CustomerRepository(IDbConnection connection) : base(connection) { }


    }
}