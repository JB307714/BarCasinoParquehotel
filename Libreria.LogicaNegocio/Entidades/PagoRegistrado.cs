using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.Entidades
{
    public abstract class PagoRegistrado
    {
        public int Id { get; set; }
        public string descripcion { get; set; }
        public decimal Monto { get; set; }
        
        
        public int IdUsuario { get; set; } 
        public Usuario Usuario { get; set; }
        
        public int IdTipoPago { get; set; } 
        public TipoGasto TipoGasto { get; set; }
        
       
        public int IdMetodoPago { get; set; }
        public MetodoPago MetodoPagos { get; set; }  
        
        
        
        [NotMapped]
       
        public decimal SaldoPendiente { get; set; }
        
        

        
    }
}
