using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.Entidades
{
    public class PagoUnico : PagoRegistrado
    {
        public DateTime FechaPago { get; set; }
        public string NroRecibo { get; set; }
        
    }
}
