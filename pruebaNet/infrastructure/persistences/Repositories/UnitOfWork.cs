using infrastructure.persistences.Contexts;
using infrastructure.persistences.Interfaces;

namespace infrastructure.persistences.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DatabaseContext _dbContext;

        public IPersonaRepository Persona { get; private set; }
        public IPolOpcionesRepository rolOpcion { get; private set; }
        public IRolRepository Rol { get; private set; }
        public ISessionRepository Session { get; private set; }
        public IUsuariosRepository Usuarios { get; private set; }

        public UnitOfWork(DatabaseContext context)
        {
            _dbContext = context;


        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public void SaveChanges()
        {
            _dbContext.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }

}
