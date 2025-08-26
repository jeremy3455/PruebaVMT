using Domain.Entities;
using Infrastructure.Persistences.Interfaces;

namespace infrastructure.persistences.Interfaces
{
    public interface IUsuariosRepository : IGenericRepository<Usuarios>  
    {
        Task<IEnumerable<Usuarios>> ListUsuarioAsync();
        Task AddUsuarioAsync(
           string UsuarioNombre,
           string UsuarioContraseña,
           string UsuarioEmail,
           string UsuarioSesionActive,
           string UsuarioEstado);
        Task UpdateUsuariosAsync(
           string UsuarioId,
           string UsuarioNombre,
           string UsuarioContraseña,
           string UsuarioEmail,
           string UsuarioSesionActive,
           string UsuarioEstado);

        Task DeleteUsuarioAsync(int UsuarioId);


    }
}
