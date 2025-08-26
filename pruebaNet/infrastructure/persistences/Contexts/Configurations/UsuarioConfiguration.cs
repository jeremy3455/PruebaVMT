using Domain.Entities;
using Infrastructure.Persistences.Interfaces;

namespace infrastructure.persistences.Interfaces
{
    public interface UsuarioConfiguration : IGenericRepository<Usuarios>
    {
        Task<IEnumerable<Usuarios>> ListUsuariosAsync();
        task
    }
}
