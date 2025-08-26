using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Request.Persona
{
    public class PersonaRequestDTO
    {
        public int idPersona { get; set; }

        public string nombre { get; set; } = null;
        public string Apellido { get; set; } = null;
        public string cedula { get; set; } = null;
        public string FechaNacimiento { get; set; } = null;
    }
}
