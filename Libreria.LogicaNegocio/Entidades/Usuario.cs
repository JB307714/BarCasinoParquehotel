
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; } 
        public string Contrasena { get; set; }
        public Rol rol { get; set; } 
        public Equipo? Equipo { get; set; }
        public List<PagoRegistrado>? PagosRegistrados { get; set; }
        
    }
}
