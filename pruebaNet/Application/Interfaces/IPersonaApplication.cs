using Application.Commons.Bases;
using Application.DTOs.Response.Persona;

namespace Application.Interfaces
{
    public interface IPersonaApplication
    {
        Task<BaseResponse<IEnumerable<PersonaResponseDTO>>> ListPersonas();
        Task<BaseResponse<bool>> AddPersona(
            string PersonaNombre,
            string PersonaApellido,
            string PersonaCedula,
            string PersonaNacimiento
            );
        Task<BaseResponse<bool>> UpdatePersona(
            string PersonaNombre,
            string PersonaApellido,
            string PersonaCedula,
            string PersonaNacimiento
            );

        Task<BaseResponse<bool>> DeletePersona( int PersonaId );


    }
}
