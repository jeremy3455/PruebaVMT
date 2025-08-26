using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response.Usuarios
{
    public class UsuariosResponseDTO
    {
        public string Usernombre { get; set; }
        public string Contraseña { get; set; }
        public string Email { get; set; }
        public char SessionActive { get; set; }
        public char Estado { get; set; }
    }
}
