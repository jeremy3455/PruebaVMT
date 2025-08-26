using Domain.Entities;
using infrastructure.persistences.Contexts;
using infrastructure.persistences.Engines;
using infrastructure.persistences.Interfaces;
using Microsoft.Data.SqlClient;

namespace infrastructure.persistences.Repositories
{
    public class UsuarioRepository : GenericRepository<Usuarios>, IUsuariosRepository
    {
        public UsuarioRepository(DatabaseContext context) : base(context) { }

        public async Task<IEnumerable<Usuarios>> ListUsuariosAsync()
        {
            return await ExecuteStoredProcedureAsync(UsuariosEngine.Procedures.List_Usuarios);
        }

        public async Task AddUsuarioAsync(
            string UsuarioNombre,
            string UsuarioContraseña,
            string UsuarioEmail,
            string UsuarioSesionActive,
            string UsuarioEstado
        )
        {
            var parameters = new[]
            {
                new SqlParameter(UsuariosEngine.Variables.Usuario_Nombre, UsuarioNombre),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Contraseña, UsuarioContraseña),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Correo, UsuarioEmail),
                new SqlParameter(UsuariosEngine.Variables.Usuario_SessionActive, UsuarioSesionActive),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Estado, UsuarioEstado)
            };

            await ExecuteNonQueryStoredProcedureAsync(UsuariosEngine.Procedures.Add_Usuarios, parameters);

        };

        public async Task UpdateUsuariosAsync(
            int UsuarioId,
            string UsuarioNombre,
            string UsuarioContraseña,
            string UsuarioEmail,
            string UsuarioSesionActive,
            string UsuarioEstado
        )
        {
            var parameters = new[]
            {
                new SqlParameter(UsuariosEngine.Variables.Usuario_Id, UsuarioId),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Nombre, UsuarioNombre),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Contraseña, UsuarioContraseña),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Correo, UsuarioEmail),
                new SqlParameter(UsuariosEngine.Variables.Usuario_SessionActive, UsuarioSesionActive),
                new SqlParameter(UsuariosEngine.Variables.Usuario_Estado, UsuarioEstado)
            };

            await ExecuteNonQueryStoredProcedureAsync(UsuariosEngine.Procedures.Update_Usuarios, parameters);    
        }

        public async Task DeleteUsuariosAsync(int UsuarioId)
        {
            var parameters = new[]
            {
                new SqlParameter(UsuariosEngine.Variables.Usuario_Id, UsuarioId)
            };
            await ExecuteNonQueryStoredProcedureAsync(UsuariosEngine.Procedures.Delete_Usuarios, parameters);
            
        }

        public Task<IEnumerable<Usuarios>> ListUsuarioAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateUsuariosAsync(string UsuarioId, string UsuarioNombre, string UsuarioContraseña, string UsuarioEmail, string UsuarioSesionActive, string UsuarioEstado)
        {
            throw new NotImplementedException();
        }

        public Task DeleteUsuarioAsync(int UsuarioId)
        {
            throw new NotImplementedException();
        }
    }
}
