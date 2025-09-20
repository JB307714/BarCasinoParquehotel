using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoPagoRecurrente : IRepoPagoRecurrente
    {
        private AplicationDBContext _context;
        public RepoPagoRecurrente(AplicationDBContext context)
        {
            _context = context;
        }
    }
}
