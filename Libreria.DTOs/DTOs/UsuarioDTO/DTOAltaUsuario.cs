using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.DTOs.DTOs.EquipoDTO;
using Libreria.DTOs.DTOs.RolDTO;

namespace Libreria.DTOs.DTOs.UsuarioDTO
{
    public class DTOAltaUsuario
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Contrasena { get; set; }
        
        public string Email { get; set; }
        
        public List<DTOEquipo> Equipos { get; set; }
        public int IdEquipo { get; set; }
        
        public List<DTORol> Rol { get; set; } // em aca tamppco se que hice
        public int idRol { get; set; } // esta conectado con el de arriba

        
    }
}
