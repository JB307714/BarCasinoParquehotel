using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoMetodoPago : IRepoMetodoPago
    {
        private AplicationDBContext _context;
        public RepoMetodoPago(AplicationDBContext context)
        {
            _context = context;
        }


        public void Add(MetodoPago metodoPago)
        {
            _context.MetodoPagos.Add(metodoPago);
            _context.SaveChanges();
        }

        public List<MetodoPago> FindAll()
        {
            return _context.MetodoPagos.ToList();
        }

        public MetodoPago FindById(int id)
        {
            return _context.MetodoPagos.FirstOrDefault(m => m.Id == id);
        }
    }
}
