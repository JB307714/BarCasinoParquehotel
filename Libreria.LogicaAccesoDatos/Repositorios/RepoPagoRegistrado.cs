using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoPagoRegistrado : IRepoPagoRegistrado
    {
        private AplicationDBContext _context;
        public RepoPagoRegistrado(AplicationDBContext context)
        {
            _context = context;
        }

        public void Add(PagoRegistrado registro)
        {
            _context.PagosRegistrados.Add(registro);
            _context.SaveChanges();
        }
    }
}
