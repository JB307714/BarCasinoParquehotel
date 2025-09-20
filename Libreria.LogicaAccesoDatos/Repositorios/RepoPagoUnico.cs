using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoPagoUnico : IRepoPagoUnico
    {
        private AplicationDBContext _context;
        public RepoPagoUnico(AplicationDBContext context)
        {
            _context = context;
        }
    }
}
