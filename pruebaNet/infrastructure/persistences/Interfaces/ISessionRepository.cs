using Domain.Entity;
using Infrastructure.Persistences.Interfaces;

namespace infrastructure.persistences.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> ListSessionAsync();

        Task AddSessionAsync(
            string SessionCreacion,
            string SessionCierre
            );
        Task UpdateDessionAsync(
            int SessionId,
            string SessionCreacion,
            string SessionCierre
            );
        Task DeleteSessionAsync(int SessionId );
            
    }
}
