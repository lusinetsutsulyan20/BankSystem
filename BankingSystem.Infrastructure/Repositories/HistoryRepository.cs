using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using Dapper;
using System.Data;
using System.Data.Common;

namespace BankingSystem.Infrastructure.Repositories
{
    public class HistoryRepository : BaseRepository<HistoryEntity>, IHistoryRepository
    {
        private readonly IDbConnection _connection;
        public HistoryRepository (IDbConnection connection) : base (connection) 
        {
            _connection = connection;
        }
    }
}