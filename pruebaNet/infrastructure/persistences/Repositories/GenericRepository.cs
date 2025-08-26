using infrastructure.persistences.Contexts;
using infrastructure.persistences.Interfaces;
using Infrastructure.Persistences.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace infrastructure.persistences.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly DatabaseContext _dbContext;
        private readonly DbSet<T> _entity;

        public GenericRepository(DatabaseContext context)
        {
            _dbContext = context;
            _entity = new DbSet<T>();
        }

        public async Task<IEnumerable<T>> ExecuteStoredProceduredAsync(
            string storedProcedure,
            params SqlParameter[] parameters
        )
        {
            var paramNames = string.Join(", ", parameters.Select(p => p.ParameterName));
            var sqlQuery = $"EXEC {storedProcedure} {paramNames}";

            return await _entity.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task ExecuteNonQueryStoredProcedureAsync(
            string storedProcedure,
            params SqlParameter[] parameters
        )
        {
            var paramNames = string.Join(", ", parameters.Select(p => p.ParameterName));
            var sqlQuery = $"EXEC {storedProcedure} {paramNames}";

            await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery, parameters);
        }

        public async Task<IEnumerable<T>> ExecuteStoredProcedureWithResultAsync(
            string storedProcedure,
            params SqlParameter[] parameters
)
        {
            var paramNames = string.Join(", ", parameters.Select(p => p.ParameterName));
            var sqlQuery = $"EXEC {storedProcedure} {paramNames}";

            return await _entity.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<TScalar> ExecuteScalarStoredProcedureAsync<TScalar>(
            string storedProcedure,
            params SqlParameter[] parameters
        )
        {
            var connection = _dbContext.Database.GetDbConnection();
            await connection.OpenAsync();

            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = storedProcedure;
                command.CommandType = System.Data.CommandType.StoredProcedure;

                foreach (var param in parameters)
                    command.Parameters.Add(param);

                var result = await command.ExecuteScalarAsync();

                if (result == null || result == DBNull.Value)
                    return default;

                return (TScalar)Convert.ChangeType(result, typeof(TScalar));
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string storedProcedure, params SqlParameter[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}
