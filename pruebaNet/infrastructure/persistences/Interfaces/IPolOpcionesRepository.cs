using Domain.Entities;
using Infrastructure.Persistences.Interfaces;

namespace infrastructure.persistences.Interfaces
{
    public interface IPolOpcionesRepository : IGenericRepository<RolOpciones>
    {
        Task<IEnumerable<RolOpciones>> listOpcionesRolAsync();
        Task AddRolOpcionesAsync(
            string RolOpcionNombre);
        Task UpdateRolOpcionesAsync(
            int RolOpcionesId,
            string RolOpcionNombre);
        Task DeleteRolOpcionesAsync( int RolOpcionesId);
    }
}
