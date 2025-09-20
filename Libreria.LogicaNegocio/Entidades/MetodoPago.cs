using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.Entidades
{
    public class MetodoPago
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public List<PagoRegistrado> PagosRegistrados { get; set; }




    }
}
