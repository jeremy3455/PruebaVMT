using Domain.Entities

using Infrastructure.Persistences.Interfaces;

namespace infrastructure.persistences.Interfaces
{
    public interface IPersonaRepository : IGenericRepository<Persona>
    {
        Task<IEnumerable<Persona>> ListPersonaAsync();

        Task AddPersonaAsync(
            string PersonaNombre,
            string PersonaApellido,
            string PersonaCedula,
            string PersonaNacimiento);
        Task UpdatePersonaAsync(
            int PersonaId,
            string PersonaNombre,
            string PersonaApellido,
            string PersonaCedula,
            string PersonaNacimiento);
        Task DeletePersonaAsync( int PersonaId );
    }
}
