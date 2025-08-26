using System.Globalization;

namespace Domain.entities
{
    internal class Usuarios
    {
        public int idUsuario {  get; set; }
        public string Usernombre { get; set;}
        public string Contraseña { get; set;}
        public string Email { get; set;}
        public char SessionActive { get; set;}
        public char Estado {  get; set;}

    }
}
