using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoMetodoPago : IRepoMetodoPago
    {
        private AplicationDBContext _context;
        public RepoMetodoPago(AplicationDBContext context)
        {
            _context = context;
        }
    }
}
