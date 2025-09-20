using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.Entidades
{
    public class PagoRegistrado
    {
        public int Id { get; set; }
        public string MetodoPago { get; set; }
        public string descripcion { get; set; }
        public decimal Monto { get; set; }
        public Usuario Usuario { get; set; }
        public TipoGasto TipoGasto { get; set; }
        public MetodoPago MetodoPagos { get; set; }  
    }
}
