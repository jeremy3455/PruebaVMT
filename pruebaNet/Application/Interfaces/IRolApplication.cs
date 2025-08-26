using Application.Commons.Bases;
using Application.DTOs.Response.Rol;

namespace Application.Interfaces
{
    public interface IRolApplication
    {
        Task<BaseResponse<IEnumerable<RolResponseDTO>>> ListRol();
        Task<BaseResponse<IEnumerable<SelectRolResponseDTO>>> ListSelectRol();

        Task<BaseResponse<bool>> AddRol(string Rolnombre);
        Task<BaseResponse<bool>> DeleteRol(int Rolid);
    }
}
