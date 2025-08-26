using Domain.Entities;

using Infrastructure.Persistences.Interfaces;

namespace infrastructure.persistences.Interfaces
{
    public interface IRolRepository : IGenericRepository<Rol>
    {
        Task<IEnumerable<Rol>> ListRolAsync();
        Task<IEnumerable<Rol>> ListSelectRoleAsync();
        Task<int> FindRoleByDataAsync(string RolNombre);
        Task AddRolAsync(string Rolnombre);
        Task UpdateRoleAsync(
            int RolID,
            string Rolnombre);
        Task DeleteRoleAsync(int RolID);
    }
}
