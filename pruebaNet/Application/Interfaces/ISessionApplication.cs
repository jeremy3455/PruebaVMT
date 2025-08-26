using Application.Commons.Bases;
using Application.DTOs.Response.Session;

namespace Application.Interfaces
{
    public interface ISessionApplication
    {
        Task<BaseResponse<IEnumerable<SessionResponseDTO>>> ListSession();
        Task<BaseResponse<bool>> AddSession(
            string SessionCreacion,
            string SessionCierre
            );
        Task<BaseResponse<bool>> UpdateSession(
            string SessionCreacion,
            string SessionCierre
            );
        Task<BaseResponse<bool>> DeleteSession();
    }
}
