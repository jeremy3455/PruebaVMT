using Application.Commons.Bases;
using Application.DTOs.Response.Usuarios;

namespace Application.Interfaces
{
    public interface IUsuariosApplication
    {
        Task<BaseResponse<IEnumerable<UsuariosResponseDTO>>> ListUsuarios();
        Task<BaseResponse<bool>> AddUsuarios(
            string UsuarioNombre,
            string UsuarioContraseña,
            string UsuarioEmail,
            string UsuarioSesionActive,
            string UsuarioEstado
            );

        Task<BaseResponse<bool>> UpdateUsuarios(
            string UsuarioNombre,
            string UsuarioContraseña,
            string UsuarioEmail,
            string UsuarioSesionActive,
            string UsuarioEstado
            );

        Task<BaseResponse<bool>> DeleteUsuarios(int UsuarioId);
    }
}
