using Application.Commons.Bases;
using Application.DTOs.Response.RolOpciones;

namespace Application.Interfaces
{
    public interface IRolOpcionesApplication
    {
        Task<BaseResponse<IEnumerable<RolOpcionesResponseDTO>>> ListRolOpciones();
        Task<BaseResponse<bool>> AddOpcionRol(string RolOpcionNombre);
        Task<BaseResponse<bool>> UpdateOpcionRol( string RolOpcionNombre);
        Task<BaseResponse<bool>> DeleteOpcionRol( int RolOpcionNombreId );
    }
}
