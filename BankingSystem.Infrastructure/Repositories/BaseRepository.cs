using BankingSystem.Domain.Attributes;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using Dapper;
using System.Data;
using System.Reflection;
using System.Text;
using TableAttribute = BankingSystem.Domain.Attributes.TableAttribute;

namespace BankingSystem.Infrastructure.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly IDbConnection _connection;
        protected readonly string _tableName;


        private static PropertyInfo[] _allProperties = GetAllProperties();
        private static PropertyInfo[] _writableProperties = GetWritableProperties(); 
        private static string _cachedTableName = GetTableName();
        private static string _insertSql = GenerateInsertSql();
        private static string _updateSql = GenerateUpdateSql();
        private static readonly string _selectColumns = GetSelectColumns();


        public BaseRepository(IDbConnection connection)
        {
            _connection = connection;
            _tableName = GetTableName();
        }

        private static string GenerateInsertSql()
        {
            var columns = string.Join(", ", _writableProperties.Select(p => $"{ToSnakeCase(p.Name)}"));
            var values = string.Join(", ", _writableProperties.Select(p => $"@{p.Name}"));

            return $@"INSERT INTO {_cachedTableName} ({columns})
                VALUES ({values})
                RETURNING id";
        }
        private static string GenerateUpdateSql()
        {
            var setClause = string.Join(", ", _writableProperties.Select(p => $"{ToSnakeCase(p.Name)} = @{p.Name}"));

            return $"UPDATE {_cachedTableName} SET {setClause} WHERE id = @Id";
        }

        private static string GetSelectColumns()
        {
            return string.Join(", ", _allProperties.Select(p => ToSnakeCase(p.Name)));
        }
        private static PropertyInfo[] GetAllProperties()
        {
            return typeof(T)
                .GetProperties()
                .Where(p => p.CanRead && !p.GetCustomAttributes<IgnoreAttribute>().Any())
                .ToArray();
        }
        private static PropertyInfo[] GetWritableProperties()
        {
            return typeof(T)
                .GetProperties()
                .Where(p => p.CanRead &&
                        p.CanWrite &&
                        p.Name != "Id" &&
                        !p.GetCustomAttributes<IgnoreAttribute>().Any())
                .ToArray();
        }

        private static string GetTableName()
        {
            var attr = typeof(T).GetCustomAttribute<TableAttribute>();
            var name = attr?.Name ?? typeof(T).Name;

            return $"\"{ToSnakeCase(name)}\"";
        }

        private static string ToSnakeCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;

            var result = new StringBuilder();

            for (int i = 0; i < input.Length; ++i)
            {
                if (i > 0 && char.IsUpper(input[i]))
                    result.Append('_');

                result.Append(char.ToLower(input[i]));
            }

            return result.ToString();
        }

        public async Task<IEnumerable<T>> GetPagedAsync(
           int pageNumber,
           int pageSize,
           string? whereClause = null,
           string? orderBy = null,
           object? parameters = null)
        {
            var offset = (pageNumber - 1) * pageSize;
            var where = string.IsNullOrEmpty(whereClause) ? "" : $"WHERE {whereClause}";
            var order = string.IsNullOrEmpty(orderBy) ? "ORDER BY id" : $"ORDER BY {orderBy}";

            var sql = $@"SELECT {_selectColumns} 
                     FROM {_tableName} 
                     {where} 
                     {order} 
                     LIMIT @PageSize OFFSET @Offset";

            var dynamicParams = new DynamicParameters(parameters);
            dynamicParams.Add("PageSize", pageSize);
            dynamicParams.Add("Offset", offset);

            return await _connection.QueryAsync<T>(sql, dynamicParams);
        }

        public virtual async Task<int> AddAsync(T entity)
        {
            return await _connection.ExecuteScalarAsync<int>(_insertSql, entity);
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            var sql = $"SELECT * FROM {_tableName} WHERE id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            var sql = $"SELECT * FROM {_tableName}";
            return await _connection.QueryAsync<T>(sql);
        }

        public virtual async Task<int> GetByIdAsync(T entity)
        {
            return await _connection.ExecuteScalarAsync<int>(_insertSql, entity);
        }

        public virtual async Task<bool> UpdateAsync(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            var rowsAffected = await _connection.ExecuteAsync(_updateSql, entity);
            return rowsAffected > 0;
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {_tableName} WHERE id = @Id";
            var rowsAffected = await _connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }


    }

}
