using Microsoft.Data.SqlClient;

namespace Infrastructure.Persistences.Interfaces
{
    public interface IGenericRepository<T>
    {
        Task<IEnumerable<T>> ExecuteStoredProcedureAsync(
            string storedProcedure,
            params SqlParameter[] parameters
        );

        Task ExecuteNonQueryStoredProcedureAsync(
            string storedProcedure,
            params SqlParameter[] parameters
        );

        Task<IEnumerable<T>> ExecuteStoredProcedureWithResultAsync(
            string storedProcedure,
            params SqlParameter[] parameters
        );
    }
}
