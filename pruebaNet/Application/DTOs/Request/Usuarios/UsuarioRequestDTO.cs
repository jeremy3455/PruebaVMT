namespace Application.DTOs.Request.Usuarios
{
    public class UsuarioRequestDTO
    {
        public string Usernombre { get; set; }
        public string Contraseña { get; set; }
        public string Email { get; set; }
        public char SessionActive { get; set; }
        public char Estado { get; set; }
    }
}
