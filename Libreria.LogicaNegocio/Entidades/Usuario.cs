
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.ValueObjects;

namespace Libreria.LogicaNegocio.Entidades
{
    public class Usuario
    {
        
        public int Id { get; set; }
        
        [Required]
        public NombreCompletoVO  NombreCompleto { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } 
        
        [Required]
        [MinLength(8)]
        public string Contrasena { get; set; }
        public Rol rol { get; set; } 
        public Equipo? Equipo { get; set; }
        public List<PagoRegistrado>? PagosRegistrados { get; set; }
        
    }
}
