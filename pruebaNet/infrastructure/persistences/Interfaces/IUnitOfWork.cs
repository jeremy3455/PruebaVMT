namespace infrastructure.persistences.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUsuariosRepository Usuarios {  get; }


        void SaveChanges();
        Task SaveChangesAsync();
    }
}
